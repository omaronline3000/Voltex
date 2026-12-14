using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using System.Security.Claims;
using Voltex.API.Helper;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Auth;
using Voltex.Core.Interfaces;

namespace Voltex.API.Controllers.v1
{
    [Authorize(Roles = "Admin,User")]
    public class UserController : BaseController
    {
        public UserController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
        [HttpGet]
        public async Task<IActionResult> PersonalInfo()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier);
            if(id is null)
            {
                return NotFound(new ProblemDetails()
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nof Found",
                    Detail = "Not Found User"
                });
            }

            var user = await _unitOfWork.userRepository.GetByIdAsync(id.Value);
            if(user is null)
            {
                return NotFound(new ProblemDetails()
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nof Found",
                    Detail = "Not Found User"
                });
            }
            var userDTO = _mapper.Map<AppUserDTO>(user);
            return Ok(new ResponseApi<AppUserDTO>(message:"Data Returned Successfully" , data: userDTO));
        }



        [HttpPut]
        public async Task<IActionResult> UpdatePersonalData(AppUserDTO data)
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier);
            if (id is null)
            {
                return NotFound(new ProblemDetails()
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nof Found",
                    Detail = "Not Found User"
                });
            }
            if(id.Value != data.Id)
            {
                return Forbid();
            }
            var Appuser = _mapper.Map<AppUser>(data);
            var result = await _unitOfWork.userRepository.UpdateAsync(Appuser);
            
            if(!result.Succeeded)
            {
                var errors = string.Join(",", result.Errors.Select(e => e.Description));
                throw new Exception(errors);
            }
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAsync()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier);
            if (id is null)
            {
                return NotFound(new ProblemDetails()
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nof Found",
                    Detail = "Not Found User"
                });
            }
            var user = await _unitOfWork.userRepository.GetByIdAsync(id.Value);
            if (user is null) {

                return NotFound(new ProblemDetails()
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nof Found",
                    Detail = "Not Found User"
                });

            }
            var res = await _unitOfWork.userRepository.DeleteAsync(user);
            if (!res.Succeeded)
            {
                var errors = string.Join(",", res.Errors.Select(e => e.Description));
                throw new Exception(errors);
            }
            return NoContent();
        }
    }
}
