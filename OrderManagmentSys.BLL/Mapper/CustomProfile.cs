using AutoMapper;
using OrderManagmentSys.BLL.DTOs;
using OrderManagmentSys.DAL.Entities;

namespace OrderManagmentSys.BLL.Mapper
{
    public class CustomProfile : Profile
    { 
        public CustomProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Order, OrderDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();

        }
    }
}
