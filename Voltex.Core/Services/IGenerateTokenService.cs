using System;
using System.Collections.Generic;
using System.Text;
using Voltex.Core.Entities.Auth;

namespace Voltex.Core.Services
{
    public interface IGenerateTokenService
    {
        string CreateAndGetToken(AppUser user);
        RefreshToken GenerateRefreshToken();
    }
}
