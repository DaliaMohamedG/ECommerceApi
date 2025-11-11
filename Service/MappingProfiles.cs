using AutoMapper;
using DomainLayer.Models;
using DomianLayer.Models.BasketModule;
using DomianLayer.Models.IdentityModule;
using DomianLayer.Models.OrderModule;
using Services.MappingProfiles;
using Shared.Dtos.BasketModule;
using Shared.Dtos.OrderModule;
using Shared.Dtos.ProductModule;
namespace Service
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            #region product
            CreateMap<ProductType, TypeResultDto>();
            CreateMap<ProductBrand, BrandResultDto>();
            CreateMap<Product, ProductResultDto>()
     .ForMember(dest => dest.productType, options => options.MapFrom(src => src.ProductType.Name))
     .ForMember(dest => dest.productBrand, options => options.MapFrom(src => src.ProductBrand.Name))
     .ForMember(dest => dest.PictureUrl, options => options.MapFrom<PictureUrlResolver>());
            #endregion
            #region basket
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();
            #endregion
            #region identity
            CreateMap<Address, AddressDto>().ReverseMap();
            #endregion
            #region order
            CreateMap<DeliveryMethod, DeliveryMethodResult>()
                     .ForMember(dest => dest.Cost, options => options.MapFrom(src => src.Cost));
            CreateMap<ShippingAddress, AddressDto>().ReverseMap();

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductId, options => options.MapFrom(src => src.Product.ProductId))
                .ForMember(dest => dest.ProductName, options => options.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.PictureUrl, options => options.MapFrom(src => src.Product.PictureUrl));
            CreateMap<Order, OrderResult>();
            #endregion

        }
    }
}
