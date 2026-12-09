using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using Voltex.Core.Entities.Auth;

namespace Voltex.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<IdentityResult> UpdateAsync(AppUser user);
        Task<IdentityResult> DeleteAsync(AppUser user);
        Task<AppUser?> GetByIdAsync(string id);
    }
}
