using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Text;
using Voltex.Core.Entities.Auth;
using Voltex.Core.Helpers;

namespace Voltex.Infrastructure.Data
{
    public class IdentitySeeder
    {
        private readonly AdminData _admin;
        private readonly UserManager<AppUser> _userManager;
        public IdentitySeeder(IOptions<AdminData> admin, UserManager<AppUser> userManager)
        {
            _admin = admin.Value;
            _userManager = userManager;
        }

        public async Task SeedAdminAsync()
        {
            var user = await _userManager.FindByEmailAsync(_admin.email);
            if(user is not null)
                return;

            var Admin = new AppUser()
            {
                UserName = _admin.UserName,
                Email = _admin.email
            };

            var res = await _userManager.CreateAsync(Admin, _admin.Password);
            if(!res.Succeeded)
                throw new Exception(res.Errors.ToList()[0].Description);

            var roleResult = await _userManager.AddToRoleAsync(Admin, "Admin");

            if (!roleResult.Succeeded)
                throw new Exception(roleResult.Errors.ToList()[0].Description);

        }

    }
}
