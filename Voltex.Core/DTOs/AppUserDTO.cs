using System;
using System.Collections.Generic;
using System.Text;

namespace Voltex.Core.DTOs
{
    public record AppUserDTO
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string  Email { get; set; }
        public AddressDTO Address { get; set; }
    }

    public record AddressDTO
    {
        public string City { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public string Street { get; set; }
    }

    public record RefreshTokenDTO
    {
        public string Access { get; set; }
        public string Refresh { get; set; }
    }
}
