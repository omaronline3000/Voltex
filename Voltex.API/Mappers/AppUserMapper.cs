using AutoMapper;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Auth;

namespace Voltex.API.Mappers
{
    public class AppUserMapper:Profile
    {
        public AppUserMapper()
        {
            CreateMap<AppUser, AppUserDTO>().ReverseMap();
        }
    }
}
