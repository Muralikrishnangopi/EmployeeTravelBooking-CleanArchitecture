using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Auth.Command.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, EmployeeDto>
    {

        private readonly IEmployeeRepository employeeRepository;
        private readonly IMapper mapper;

        public LoginCommandHandler(IEmployeeRepository employeeRepository,IMapper mapper)
        {
           
            this.employeeRepository = employeeRepository;
            this.mapper = mapper;
        }
        public async Task<EmployeeDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            
            var employee=await employeeRepository.CheckEmployeeExists(request.Email!, request.Password!);
            if (employee != null)
            {
                var result = mapper.Map<EmployeeDto>(employee);
                return result;
            }
            return null!;
        }

       
    }
}
