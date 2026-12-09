using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System.ComponentModel.Design;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Claims;
using Voltex.API.Helper;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Auth;
using Voltex.Core.Interfaces;
using Voltex.Core.Services;
namespace Voltex.API.Controllers.v1
{
    [ApiVersion("1.0")]
    public class AccountController : BaseController
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<AppUser> _userManager;
        private readonly IGenerateTokenService _generateToken;
        private readonly ILogger<AccountController> _logger;
        public AccountController(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration, UserManager<AppUser> userManager, IGenerateTokenService generateToken, ILogger<AccountController> logger) : base(unitOfWork, mapper)
        {
            _configuration = configuration;
            _userManager = userManager;
            _generateToken = generateToken;
            _logger = logger;
        }

        [HttpGet("IsAuth")]
        public IActionResult IsAuthenticated()
        {
            return User.Identity.IsAuthenticated ? Ok() : NotFound();
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO data)
        {
            var result = await _unitOfWork.authentication.RegisterAsync(data);
            if(result.StartsWith("This"))
            {
                return Conflict(new ProblemDetails()
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Conflict on some data",
                    Detail = result
                });
            }
            else if(result != "Done")
            {
                return BadRequest(new ProblemDetails()
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Bad Request",
                    Detail = result
                });
            }
            else return StatusCode(statusCode: StatusCodes.Status201Created , new ResponseApi<string>(message: "User Created Successfully" , data: @$"'email':'{data.Email}'"));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO data) {

             var  result =  await _unitOfWork.authentication.LoginAsync(data);
            if (result is null)
            {
                return Unauthorized(new ProblemDetails()
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "Email or Password are invalid"
                });
            }
            var (access, refresh) = result.Value;
            (string, string)? tokens = result;
            Response.Cookies.Append("token", access, new CookieOptions()
            {
                HttpOnly = true,
                Secure = true,
                Domain = "localhost",
                SameSite = SameSiteMode.Strict,
                IsEssential = true,
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JWT:AccessTokenExpirationPeriod"]!))
            });

            Response.Cookies.Append("X-RefreshToken", refresh, new CookieOptions()
            {
                HttpOnly = true,
                Secure = true,
                Domain = "localhost",
                SameSite = SameSiteMode.Strict,
                IsEssential = true,
                Expires = DateTime.UtcNow.AddDays(double.Parse(_configuration["JWT:RefreshTokenExpirationPeriod"]!))
            });


            return Ok(new { message = "Logged in successfully" });
        }

        [HttpPost("refresh-token")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshtoken = Request.Cookies["X-RefreshToken"];
            if(refreshtoken is null)
            {
                return Unauthorized(new ProblemDetails()
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "the token is missing"
                });
            }

            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(r => r.Token == refreshtoken));

            if(user is null)
            {
                return Unauthorized(new ProblemDetails()
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "the refresh token is invalid"
                });
            }
            var existingToken = user.RefreshTokens.Single(r => r.Token == refreshtoken);

            if (!existingToken.IsActive)
            {
                return Unauthorized(new ProblemDetails()
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "Refresh Token is inactive"
                });
            }
            
            existingToken.ExpiresAt = DateTime.UtcNow;
            existingToken.RevokedAt = DateTime.UtcNow;
            var newRefresh = _generateToken.GenerateRefreshToken();
            existingToken.ReplacedByToken = newRefresh.Token;
            user.RefreshTokens.Add(newRefresh);
            var res = await _userManager.UpdateAsync(user);

            if (!res.Succeeded)
            {
                _logger.LogError("User Updates Failed while creating new refresh token");
                throw new Exception("User Updates Falied");
            }

            var roles = await _userManager.GetRolesAsync(user);

            var newAccess = _generateToken.CreateAndGetToken(user,(List<string>?)roles);

            Response.Cookies.Append("token", newAccess, new CookieOptions()
            {
                HttpOnly = true,
                Secure = true,
                Domain = "localhost",
                SameSite = SameSiteMode.Strict,
                IsEssential = true,
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JWT:AccessTokenExpirationPeriod"]!))
            });

            Response.Cookies.Append("X-RefreshToken", newRefresh.Token, new CookieOptions()
            {
                HttpOnly = true,
                Secure = true,
                Domain = "localhost",
                SameSite = SameSiteMode.Strict,
                IsEssential = true,
                Expires = DateTime.UtcNow.AddDays(double.Parse(_configuration["JWT:RefreshTokenExpirationPeriod"]!))
            });

            return Ok(new { message = "Refreshed Successfully" });
        }

        [HttpPost("revoke")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Revoke()
        {
            var refreshtoken = Request.Cookies["X-RefreshToken"];
            if (refreshtoken is null)
            {
                return Unauthorized(new ProblemDetails()
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "the token is missing"
                });
            }

            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(r => r.Token == refreshtoken));

            if (user is null)
            {
                return NotFound(new ProblemDetails()
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "NotFound",
                    Detail = "Not Found this token"
                });
            }
            var existingToken = user.RefreshTokens.Single(r => r.Token == refreshtoken);

            if (!existingToken.IsActive)
            {
                return BadRequest(new ProblemDetails()
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Bad Request",
                    Detail = "Refresh Token is inactive"
                });
            }

            existingToken.RevokedAt = DateTime.UtcNow;
            var res = await _userManager.UpdateAsync(user);
            if (!res.Succeeded)
            {
                _logger.LogError("User Updates Failed while revoking refresh token");
                throw new Exception("User Updates Falied");
            }
            Response.Cookies.Delete("token");
            Response.Cookies.Delete("X-RefreshToken");

            return NoContent();
        }


        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(ActiveEmailDTO emailDTO)
        {
            var res = await _unitOfWork.authentication.ConfirmEmailAsync(emailDTO);

            if (res)
            {
                return Ok(new { message = "Email Confirmed" });

            }
            return NotFound(new ProblemDetails()
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = "Email is not exist"
            });

        }
        [HttpGet("forget-password")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> ForgetPassword(string email)
        {
            var res = await _unitOfWork.authentication.SendResetPasswordEmailAsync(email);
            if (res)
            {
                return Ok(new { message = "password reset link sent for this email" });
            }
            return NotFound(new ProblemDetails()
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = "This email is not exist"
            });
        }

        [HttpPost("reset-password")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDTO resetPassword)
        {
            var res = await _unitOfWork.authentication.ResetPasswordAsync(resetPassword);
            if(res == "Password Reset Successfully")
            {

                return Ok(new { message = res });


            }
            else if(res == "This user is not exist")
            {
                return NotFound(new ProblemDetails()
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Not Found",
                    Detail = res
                });
            }
            else return BadRequest(new ProblemDetails()
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Bad Request",
                Detail = res
            });

        }
        [HttpPost("make-admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MakeUserAdmin(string id)
        {
            var TargetUser = await _userManager.FindByIdAsync(id);
            if(TargetUser is null)
            {
                return NotFound(new ProblemDetails()
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Not Found",
                    Detail = "Not Found User"
                }); 
            }
          var res = await _userManager.AddToRoleAsync(TargetUser, "Admin");
            if (!res.Succeeded)
            {
                return BadRequest(new ProblemDetails()
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Bad Request",
                    Detail = res.Errors.ToList()[0].Description
                });
            }
            return NoContent();
        }
    }
}
