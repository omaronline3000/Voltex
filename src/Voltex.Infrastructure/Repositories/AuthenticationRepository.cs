using Castle.Core.Logging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Auth;
using Voltex.Core.Helpers;
using Voltex.Core.Interfaces;
using Voltex.Core.Services;
using Voltex.Infrastructure.Data;
namespace Voltex.Infrastructure.Repositories
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IGenerateTokenService _generateToken;
        private readonly ILogger<AuthenticationRepository> _logger;
        public AuthenticationRepository(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IEmailService emailService, IConfiguration configuration, IGenerateTokenService generateToken, AppDbContext context, ILogger<AuthenticationRepository> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _configuration = configuration;
            _generateToken = generateToken;
            _context = context;
            _logger = logger;
        }
        public async Task<string> RegisterAsync(RegisterDTO info)
        {
  
            if(await _userManager.FindByNameAsync(info.UserName) is not null)
            {
                return "This UserName is already Exists";
            }

            if(await _userManager.FindByEmailAsync(info.Email) is not null)
            {
                return "This Email is already Exists";
            }

            AppUser user = new()
            {
                Email = info.Email,
                UserName = info.UserName,
                Address = new Address()
                {
                    City = info.Address.City,
                    Street = info.Address.Street,
                    ZipCode = info.Address.ZipCode,
                    Country = info.Address.Country
                }
            };
            var res = await _userManager.CreateAsync(user, info.Password);
            if (!res.Succeeded)
            {
                return res.Errors.ToList()[0].Description;
            }
            var roleResult = await _userManager.AddToRoleAsync(user, "User");
            if (!roleResult.Succeeded)
            {
                return roleResult.Errors.ToList()[0].Description;
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            await SendConfirmationMailAsync(user.Email,token);

            return "Done";
        }


        public async Task<(string access ,string refresh)?> LoginAsync(LoginDTO info)
        {
            var user = await _userManager.FindByEmailAsync(info.Email);
            if (user is null || 
                !(await _signInManager.CheckPasswordSignInAsync(user, info.Password, true)).Succeeded
                || !user.EmailConfirmed
                )
            {
                return null;
            }
            var roles = await _userManager.GetRolesAsync(user);

            var refreshToken = _generateToken.GenerateRefreshToken();
            string refresh = refreshToken.Token;
            user.RefreshTokens.Add(refreshToken);

            var res = await _userManager.UpdateAsync(user);
            if (!res.Succeeded)
            {
                _logger.LogError("User Updates Failed while creating new refresh token");
                throw new Exception("User Updates Falied");
            }

            var access = _generateToken.CreateAndGetToken(user, (List<string>?)roles);

            return (access, refresh);

        }

        public async Task SendConfirmationMailAsync(string Email, string token)
        {
            var encodedToken = WebUtility.UrlEncode(token);
            await _emailService.SendEmailAsync(Email, "Confirmation Mail", EmailBody.MailBody(Email , encodedToken , "confirm-mail", "Confirm Your Account"));
        }

        public async Task<bool> SendResetPasswordEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return false;
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(token);
            await _emailService.SendEmailAsync(user.Email!, "Reset Password", EmailBody.MailBody(email , encodedToken , "reset-password", "Reest Your Password"));
            return true;
        }

        public async Task<bool> ConfirmEmailAsync(ActiveEmailDTO emaildto)
        {
            var user = await _userManager.FindByEmailAsync(emaildto.Email);
            
            if(user is null)
            {
                return false;
            }

            var res = await _userManager.ConfirmEmailAsync(user, emaildto.Token);
            if (!res.Succeeded)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                await SendConfirmationMailAsync(user.Email!, token);
            }
            return true;
        }

        
        public async Task<string> ResetPasswordAsync(ResetPasswordDTO resetpassword)
        {
            var user = await _userManager.FindByEmailAsync(resetpassword.Email);
            if(user is null)
            {
                return "This user is not exist";
            }
            var res = await _userManager.ResetPasswordAsync(user , resetpassword.Token , resetpassword.Password);
            if (res.Succeeded)
            {
                return "Password Reset Successfully";
            }
            else return res.Errors.ToList()[0].Description;
        }

        public async Task<bool> UpdateAddressAsync(string email, Address address)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return false;
            }
            var UserAddress = await _context.addresses.FirstOrDefaultAsync(a => a.AppUserId == user.Id);
           

            UserAddress.City = address.City;
            UserAddress.Country = address.Country;
            UserAddress.ZipCode = address.ZipCode;
            UserAddress.Street = address.Street;
            _context.addresses.Update(UserAddress);

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Address> GetUserAddressAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if(user is null)
            {
                return null!;
            }
            var address = await _context.addresses.FirstOrDefaultAsync(a => a.AppUserId == user.Id);
            return address;
        }
    }
}