using AutoMapper;
using EmployeeAPI.DTOs;
using EmployeeAPI.Entities;

namespace EmployeeAPI.Mappings;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<CreateEmployeeDto, EmployeeLinq>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? string.Empty))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.CreatedBy) ? "1" : src.CreatedBy))
            .ForMember(dest => dest.EmpId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

        CreateMap<UpdateEmployeeDto, EmployeeLinq>()
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.UpdatedBy) ? "1" : src.UpdatedBy))
            .ForMember(dest => dest.EmpId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());
    }
}

