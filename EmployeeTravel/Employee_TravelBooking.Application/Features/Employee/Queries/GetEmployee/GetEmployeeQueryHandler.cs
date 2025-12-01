using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Queries.GetEmployee
{
    public class GetEmployeeQueryHandler : IRequestHandler<GetEmployeeQuery, EmployeeDto>
    {
        private readonly IMapper mapper;
        private readonly IEmployeeRepository employeeRepository;

        public GetEmployeeQueryHandler(IMapper mapper,IEmployeeRepository employeeRepository)
        {
            this.mapper = mapper;
            this.employeeRepository = employeeRepository;
        }
        public async Task<EmployeeDto> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
        {
            var employee = await employeeRepository.getEmployeeByIdWithDepartment(request.Id);
            if (employee == null)
            {
                throw new NotFoundException(nameof(employee),request.Id);
            }
            var result=mapper.Map<EmployeeDto>(employee);
            return result;
        }
    }
}
