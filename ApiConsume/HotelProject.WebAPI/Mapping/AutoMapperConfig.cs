using AutoMapper;
using HotelProject.DtoLayer.Dtos.MessageCategoryDto;
using HotelProject.DtoLayer.Dtos.RoomDto;
using HotelProject.EntityLayer.Concrete;

namespace HotelProject.WebAPI.Mapping
{
    public class AutoMapperConfig:Profile

    {
        public AutoMapperConfig()
        {
            CreateMap<RoomAddDto, Room>().ReverseMap();
            CreateMap<RoomUpdateDto, Room>().ReverseMap();
            CreateMap<MessageCategoryAddDto, MessageCategory>().ReverseMap();
            CreateMap<MessageCategoryUpdateDto, MessageCategory>().ReverseMap();
            
        }
    }
}
