using AutoMapper;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Orders.Mapping;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<OrderLine, OrderLineDto>()
            .ForMember(dest => dest.InventoryItemName, opt => opt.MapFrom(src => src.InventoryItem.Name))
            .ForMember(dest => dest.InventoryItemSku, opt => opt.MapFrom(src => src.InventoryItem.SKU));

        CreateMap<OrderEvent, OrderEventDto>();

        CreateMap<CreateOrderDto, Order>();
        CreateMap<CreateOrderLineDto, OrderLine>();
    }
} 