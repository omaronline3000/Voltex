//using AutoMapper;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using System.Security.Claims;
//using Voltex.Core.Interfaces;

//namespace Voltex.API.Controllers.v1
//{
//    [Authorize(Roles = "Admin,User")]
//    public class UserController : BaseController
//    {
//        public UserController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
//        {
//        }
//        [HttpGet]
//        //public async Task<IActionResult> PersonalInfo()
//        //{
//        //    var user = User.FindFirst(ClaimTypes.NameIdentifier);
//        //    if(user is null)
//        //    {
//        //        return NotFound(new ProblemDetails()
//        //        {
//        //            Status = StatusCodes.Status404NotFound,
//        //            Title = "Nof Found",
//        //            Detail = "Not Found User"
//        //        });
//        //    }


//        //}





//        /*
         
//        [HttpGet("address")]
//        public async Task<IActionResult> UserAddress()
//        {
//            var email = User.FindFirst(ClaimTypes.Email)?.Value;
//            var address = await _unitOfWork.authentication.GetUserAddressAsync(email);
//            var result = _mapper.Map<AddressDTO>(address);
//            return Ok(new ResponseApi<AddressDTO>(message: "Data Returned Successfully", data: result));
//        }

//        [HttpPut("address")]
//        public async Task<IActionResult> UpdateAddress(AddressDTO addressdto)
//        {
//            var email = User.FindFirst(ClaimTypes.Email)?.Value;
//            var address = _mapper.Map<Address>(addressdto);
//            var res = await _unitOfWork.authentication.UpdateAddressAsync(email, address);
//            if (res)
//            {
//                return Ok(new { message = "Address Upaded Successfully" });
//            }
//            return BadRequest(new ProblemDetails()
//            {
//                Status = StatusCodes.Status400BadRequest,
//                Title = "Bad Request"
//            });
//        }
//         */
//    }
//}
