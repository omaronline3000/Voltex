using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Voltex.Core.Entities.Auth
{
    public class AppUser:IdentityUser
    {
        public string DisplayName { get; set; }
        public virtual Address Address { get; set; }
        public virtual List<RefreshToken> RefreshTokens { get; set; } = new();

    }
}
