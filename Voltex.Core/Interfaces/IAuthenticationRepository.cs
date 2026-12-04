using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Auth;

namespace Voltex.Core.Interfaces
{
    public interface IAuthenticationRepository
    {
        Task<string> RegisterAsync(RegisterDTO info);
        Task<(string access, string refresh)?> LoginAsync(LoginDTO info);
        Task<bool> ConfirmEmailAsync(ActiveEmailDTO emaildto);
        Task<bool> SendResetPasswordEmailAsync(string email);
        Task<string> ResetPasswordAsync(ResetPasswordDTO resetpassword);
        Task<bool> UpdateAddressAsync(string email, Address address);
        Task<Address> GetUserAddressAsync(string email);

    }
}
