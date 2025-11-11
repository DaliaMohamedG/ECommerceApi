using AutoMapper;
using DomianLayer.Models.OrderModule;
using Microsoft.Extensions.Configuration;
using Shared.Dtos.OrderModule;


namespace Service
{
    internal class OrderItemPictureUrlResolver(IConfiguration configuration) : IValueResolver<OrderItem, OrderItemDto, string>
    {

        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.Product.PictureUrl))
                return string.Empty;

            var url = $"{configuration.GetSection("URLS")["BaseUrl"]}{source.Product.PictureUrl}";
            return url;
        }
    }
}
