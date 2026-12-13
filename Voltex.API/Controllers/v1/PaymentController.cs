using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using Voltex.API.Helper;
using Voltex.Core.Entities.Cart;
using Voltex.Core.Services;
using Voltex.Infrastructure.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Voltex.API.Controllers.v1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,User")]
    [ApiVersion("1.0")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly PaymobWebhookService _paymobWebhookService;
        public PaymentController(IPaymentService paymentService, PaymobWebhookService paymobWebhookService)
        {
            _paymentService = paymentService;
            _paymobWebhookService = paymobWebhookService;
        }
        [HttpPost("create-invoice")]
        public async Task<IActionResult> Create(int orderId)
        {

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var checkoutUrl = await _paymentService.CreatePaymentAsync(orderId, email);

            if (checkoutUrl is null)
                return Forbid();

            if (checkoutUrl.StartsWith("Error"))
                return BadRequest(checkoutUrl);

            return StatusCode(statusCode: StatusCodes.Status201Created, new ResponseApi<string>(message: "Payment Data Created", data: checkoutUrl));
        }
        [AllowAnonymous]
        [HttpPost("webhook")]
        public async Task<IActionResult> ProccessedCallback([FromBody] JsonElement callback)
        {
            var hmac = Request.Query["hmac"].ToString();
            if(!_paymobWebhookService.VerifyHmac(callback , hmac))
            {
                return Unauthorized();
            }
            await _paymobWebhookService.ProcessCallbackAsync(callback);
            return Ok();
        }

    }
}
