using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, Unit>
    {
        private readonly IMapper mapper;
        private readonly IEmployeeRepository employeeRepository;
        private PasswordHasher<Domain.Employee> passwordHasher;
        public UpdateEmployeeCommandHandler(IMapper mapper,IEmployeeRepository employeeRepository)
        {
            this.mapper = mapper;
            this.employeeRepository = employeeRepository;
            passwordHasher = new PasswordHasher<Domain.Employee>();
        }
        public async Task<Unit> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employeeData = await employeeRepository.GetByIdAsync(request.Id);
            if (employeeData == null)
            {
                throw new NotFoundException("Employee Not Found");
            }
            var employeeToUpdate = mapper.Map<Domain.Employee>(request);
            await employeeRepository.UpdateAsync(employeeToUpdate);
            return Unit.Value;
        }
    }
}
