using AutoMapper;
using DTO;
using Entities;

namespace EF.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDTOResponse>();
        CreateMap<UserDTORequest, User>();
        CreateMap<UserLog, UserDTOResponse>().ReverseMap();
        CreateMap<Product, ProductDTOResponse>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category == null ? null : src.Category.CategoryName));
        CreateMap<Product, ProductDTORequest>();
        CreateMap<Category, CategoryDTOResponse>();
        CreateMap<Category, CategoryDTORequest>();
        CreateMap<Order, OrderDTOResponse>().ForCtorParam("UserName", opt => opt.MapFrom(src => src.User == null ? null : src.User.FirstName + " " + src.User.LastName));
        CreateMap<Order, OrderDTORequest>();
        CreateMap<OrderItem, OrderItemDTOResponse>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product == null ? null : src.Product.ProductName));
        CreateMap<OrderItem, OrderItemDTORequest>();
        CreateMap<OrderDTORequest, Order>();
        CreateMap<OrderItemDTORequest, OrderItem>();
    }
}
