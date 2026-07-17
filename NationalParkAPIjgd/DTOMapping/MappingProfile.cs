using AutoMapper;
using NationalParkAPIjgd.Models;
using NationalParkAPIjgd.Models.DTOs;


namespace NationalParkAPIjgd.DTOMapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<NationalPark, NationalParkDto>().ReverseMap();
            CreateMap<TrailDto, Trail>().ReverseMap();
        }
    }
}
