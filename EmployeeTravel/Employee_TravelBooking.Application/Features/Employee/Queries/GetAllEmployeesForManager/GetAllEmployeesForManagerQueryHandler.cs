using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployeesForManager
{
    public class GetAllEmployeesForManagerQueryHandler : IRequestHandler<GetAllEmployeesForManagerQuery, List<EmployeeDto>>
    {
        private readonly IMapper mapper;
        private readonly IEmployeeRepository employeeRepository;

        public GetAllEmployeesForManagerQueryHandler(IMapper mapper, IEmployeeRepository employeeRepository)
        {
            this.mapper = mapper;
            this.employeeRepository = employeeRepository;
        }
        public async Task<List<EmployeeDto>> Handle(GetAllEmployeesForManagerQuery request, CancellationToken cancellationToken)
        {
            var result = await employeeRepository.GetEmployeesByManagerIdAsync(request.Id);
            var employees = mapper.Map<List<EmployeeDto>>(result);
            return employees;
        }
    }
}
