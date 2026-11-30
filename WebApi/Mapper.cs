using AutoMapper;
using DTO;
using Entity.Models;


namespace EF.Mapping;

public sealed class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserDTOResponse>();

        CreateMap<UserDTORequest, User>();
        CreateMap<Product, ProductDTO>();
        CreateMap<Category, CategoryDTO>();

        CreateMap<OrderItem, OrderItemDTO>().ReverseMap();


        CreateMap<Order, OrderResDTO>();
        CreateMap<OrderReqDTO,Order>();





        //        .ForCtorParam(
        //            nameof(UserDTORequet.FullName),
        //            options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"));
        //
    }
}
