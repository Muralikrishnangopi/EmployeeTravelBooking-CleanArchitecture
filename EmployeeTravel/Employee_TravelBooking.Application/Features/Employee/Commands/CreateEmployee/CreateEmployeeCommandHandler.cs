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

namespace Employee_TravelBooking.Application.Features.Employee.Commands.CreateEmployee
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, int>
    {
        private readonly IMapper mapper;
        private readonly IEmployeeRepository employeeRepository;
        private PasswordHasher<Domain.Employee> passwordHasher;
        public CreateEmployeeCommandHandler(IMapper mapper,IEmployeeRepository employeeRepository)
        {
            this.mapper = mapper;
            this.employeeRepository = employeeRepository;
            passwordHasher=new PasswordHasher<Domain.Employee>();
        }
        public async Task<int> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            bool emailExists =await employeeRepository.CheckEmailExistsAsync(request.Email!);
            if (emailExists)
            {
                throw new NotFoundException("Email Already Exist!!!");
            }
            var employeeToCreate = mapper.Map<Domain.Employee>(request);
            employeeToCreate.Password = passwordHasher.HashPassword(employeeToCreate, request.Password);
            await employeeRepository.CreateAsync(employeeToCreate);
            return employeeToCreate.Id;
        }
    }
}
