using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Auth.Command.ChangePassword
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, bool>
    {
        private readonly IMapper mapper;
        private readonly IEmployeeRepository employeeRepository;
        private readonly PasswordHasher<Domain.Employee> passwordHasher;
        public ChangePasswordCommandHandler(IMapper mapper,IEmployeeRepository employeeRepository)
        {
            this.mapper = mapper;
            this.employeeRepository = employeeRepository;
            passwordHasher=new PasswordHasher<Domain.Employee>();
        }
        public async  Task<bool> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var result =await employeeRepository.CheckEmployeeExists(request.EmailId!,request.OldPassword!);
            if (result != null)
            {
                result.Password = passwordHasher.HashPassword(result, request.NewPassword);
                await employeeRepository.UpdateAsync(result);
                return true;
            }
            return false;
        }
    }
}
