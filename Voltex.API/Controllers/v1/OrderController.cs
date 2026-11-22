using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Voltex.API.Helper;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Order;
using Voltex.Core.Services;
namespace Voltex.API.Controllers.v1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrderController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }
        [HttpPost]
        public async Task<IActionResult> Create(AddOrderDTO orderdto)
        {
            string email = User.FindFirst(ClaimTypes.Email)?.Value;
            var order = await _orderService.CreateOrderAsync(orderdto, email);
            return StatusCode(statusCode: StatusCodes.Status201Created, new { message = "Order Created Successfully", data = order });
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            string email = User.FindFirst(ClaimTypes.Email)?.Value;
            var order = await _orderService.GetAllOrdersAsync(email);
            return Ok(new ResponseApi<IReadOnlyList<OrderDTO>>(message: "Data Returned Successfully", data: order));
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            string email = User.FindFirst(ClaimTypes.Email)?.Value;
            var order = await _orderService.GetOrderByIdAsync(id, email);
            return Ok(new ResponseApi<OrderDTO>(message: "Data Returned Successfully", data: order));
        }

        [HttpGet("DeliverMethods")]
        public async Task<IActionResult> DeliveryMethods()
        {
            var delivery = await _orderService.GetDeliveryMethodsAsync();
            var res = _mapper.Map<IReadOnlyList<DeliveryMethodsDTO>>(delivery);
            return Ok(new ResponseApi<IReadOnlyList<DeliveryMethodsDTO>>(message: "Data Returned Successfully", data: res));
        }

    }
}
