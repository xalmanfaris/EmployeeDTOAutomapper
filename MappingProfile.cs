using AutoMapper;
using YourProject.DTOs;
using YourProject.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace YourProject.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department.Name));
        }
    }
}
