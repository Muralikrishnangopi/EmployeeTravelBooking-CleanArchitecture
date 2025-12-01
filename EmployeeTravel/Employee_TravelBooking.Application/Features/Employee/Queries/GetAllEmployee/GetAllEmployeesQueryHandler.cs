using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using MediatR;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee
{
    public class GetAllEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, List<EmployeeDto>>
    {
        private readonly IMapper mapper;
        private readonly IEmployeeRepository employeeRepository;

        public GetAllEmployeesQueryHandler(IMapper mapper,IEmployeeRepository employeeRepository)
        {
            this.mapper = mapper;
            this.employeeRepository = employeeRepository;
        }
        public async Task<List<EmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
        {
            var allEmployees = await employeeRepository.GetAllAsync();
            var result=mapper.Map<List<EmployeeDto>>(allEmployees);
            return result;
        }
    }
}
