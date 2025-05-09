using AutoMapper;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Projects.Mapping;

public class ProjectMappingProfile : Profile
{
    public ProjectMappingProfile()
    {
        CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
    }
} 