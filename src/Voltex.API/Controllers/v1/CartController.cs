using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Voltex.API.Helper;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Cart;
using Voltex.Core.Interfaces;

namespace Voltex.API.Controllers.v1
{
    [Authorize(Roles = "Admin,User")]
    [ApiVersion("1.0")]
    public class CartController : BaseController
    {
        public CartController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            if(User.FindFirst(ClaimTypes.NameIdentifier)!.Value != id)
            {
                return Forbid();
            }

            var cart = await _unitOfWork.cartRepository.GetCartAsync(id);
            if(cart is null)
            {
                cart = new Cart();
                // return Ok(new ResponseApi<Cart>(message: "Data Returned Successfully", data: cart));
                return NotFound(new {message = "This Cart is not exist"});
            }
            return Ok(new ResponseApi<Cart>(message: "Data Returned Successfully" , data: cart));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCart(CartDTO cartDto)
        {
            
            var cart = new Cart();
            if (!string.IsNullOrEmpty(cartDto.Id))
            {
                if (User.FindFirst(ClaimTypes.NameIdentifier)!.Value != cartDto.Id) return Forbid();

                else cart = await _unitOfWork.cartRepository.GetCartAsync(cartDto.Id);
            }

            else cart.Id = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;


            foreach (var item in cartDto.Items)
            {
                cart.Items.Add(item);
            }

            var (state , message) = await _unitOfWork.cartRepository.CheckItemsExistance(cart);
           
            if(!state)
                return BadRequest(message);

            var res = await _unitOfWork.cartRepository.UpdateCartAsync(cart) ?? throw new Exception();

            cartDto = _mapper.Map<CartDTO>(cart);

            return Ok(new ResponseApi<CartDTO>(message: "Data Saved Successfully", data: cartDto));
            
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delet(string id)
        {
            if (User.FindFirst(ClaimTypes.NameIdentifier)!.Value != id)
            {
                return Forbid();
            }

            var cart = await _unitOfWork.cartRepository.DeleteCartAsync(id);
            if (!cart)
            {
                return NotFound(new ProblemDetails()
                {
                    Status = 404,
                    Title = "Not Found",
                    Detail = "Not Found Cart with that Id"
                });
            }
            return NoContent();
        }
    }
}