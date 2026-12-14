using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Voltex.Core.Entities.Auth;
using Voltex.Core.Interfaces;
using Voltex.Infrastructure.Data;

namespace Voltex.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<AppUser> _userManager;
        public UserRepository(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<IdentityResult> DeleteAsync(AppUser user)
        {
           var res = await  _userManager.DeleteAsync(user);
            return res;
        }

        public async Task<IdentityResult> UpdateAsync(AppUser user)
        {
            var res = await _userManager.UpdateAsync(user);
            return res;
        }

       public async Task<AppUser?> GetByIdAsync(string id)
        {
            var res = await _userManager.FindByIdAsync(id);
            return res;
        }
    }
}
