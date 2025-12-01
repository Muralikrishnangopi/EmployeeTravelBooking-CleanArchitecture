using AutoMapper;

using Employee_TravelBooking.Application.Features.Department.Commands.CreateDepartment;
using Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartment;
using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using Employee_TravelBooking.Application.Features.Employee.Commands.CreateEmployee;
using Employee_TravelBooking.Application.Features.Employee.Commands.UpdateEmployee;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.CreateTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.UpdateTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using Employee_TravelBooking.Domain;


namespace Employee_TravelBooking.Application.MappingProfiles
{
    public class EmployeeTravelBookingProfiles:Profile
    {
        public EmployeeTravelBookingProfiles()
        {
            CreateMap<Department,DepartmentDto>().ReverseMap();
            CreateMap<EmployeeDto, Employee>().ReverseMap();
            CreateMap<CreateEmployeeCommand, Employee>();
            CreateMap<UpdateEmployeeCommand, Employee>();
            CreateMap<TravelRequest, TravelRequestDto>().ReverseMap();
            CreateMap<UpdateTravelRequestCommand, TravelRequest>();
            CreateMap<CreateTravelRequestCommand, TravelRequest>();
            CreateMap<CreateDepartmentCommand, Department>();
            CreateMap<UpdateDepartmentCommand, Department>();
            CreateMap<DepartmentDto, Department>().ReverseMap();
        }
    }
}
