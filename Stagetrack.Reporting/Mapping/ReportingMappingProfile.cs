using AutoMapper;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Models;
using TaskStatus = Stagetrack.SharedKernel.Models.TaskStatus;

namespace Stagetrack.Reporting.Mapping;

public class ReportingMappingProfile : Profile
{
    public ReportingMappingProfile()
    {
        CreateMap<ReportLog, ReportLogDto>();
        CreateMap<ReportLogDto, ReportLog>();

        // Inventory mappings
        CreateMap<InventoryItem, TopItemDto>()
            .ForMember(dest => dest.TotalQuantity, opt => opt.MapFrom(src => src.QuantityOnHand))
            .ForMember(dest => dest.TotalValue, opt => opt.MapFrom(src => src.UnitPrice * src.QuantityOnHand))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
            .ForMember(dest => dest.OrderCount, opt => opt.MapFrom(src => src.OrderLines != null ? src.OrderLines.Count : 0))
            .ForMember(dest => dest.AverageOrderValue, opt => opt.MapFrom(src => 
                src.OrderLines != null && src.OrderLines.Any() ? 
                src.OrderLines.Average(ol => ol.QuantityOrdered) : 0));

        CreateMap<InventoryItem, StockAgingDto>()
            .ForMember(dest => dest.CurrentStock, opt => opt.MapFrom(src => src.QuantityOnHand))
            .ForMember(dest => dest.StockValue, opt => opt.MapFrom(src => src.UnitPrice * src.QuantityOnHand))
            .ForMember(dest => dest.LastMovementDate, opt => opt.MapFrom(src => src.UpdatedAt.HasValue ? src.UpdatedAt.Value : src.CreatedAt))
            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => 
                src.CompanyId.HasValue ? src.CompanyId.Value.ToString() : 
                src.OwnerCompanyId.HasValue ? src.OwnerCompanyId.Value.ToString() : "Unknown"));

        // Project mappings
        CreateMap<Project, ProjectSummaryDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
            .ForMember(dest => dest.TaskCount, opt => opt.MapFrom(src => src.Tasks != null ? src.Tasks.Count : 0))
            .ForMember(dest => dest.CompletedTasks, opt => opt.MapFrom(src => 
                src.Tasks != null ? src.Tasks.Count(t => t.Status == Stagetrack.SharedKernel.Models.TaskStatus.Completed) : 0));
    }
}