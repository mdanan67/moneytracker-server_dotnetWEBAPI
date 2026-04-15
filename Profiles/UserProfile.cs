using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using pocker_server.Dtos;
using pocker_server.model;

namespace pocker_server.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<userDto, User>()
         .ForMember(dest => dest.firstName, opt => opt.MapFrom(src => src.FullName))
         .ForMember(dest => dest.lastName, opt => opt.Ignore())
         .ForMember(dest => dest.type, opt => opt.Ignore())
         .ReverseMap();
        }
    }
}