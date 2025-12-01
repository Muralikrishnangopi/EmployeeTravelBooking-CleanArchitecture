using Employee_TravelBooking.Application.Contracts.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Auth.Command.ForgotPassword
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, bool>
    {
        private readonly PasswordHasher<Domain.Employee> passwordHasher;
        private readonly IEmployeeRepository employeeRepository;

        public ForgotPasswordCommandHandler(IEmployeeRepository employeeRepository)
        {
            passwordHasher = new PasswordHasher<Domain.Employee>();
            this.employeeRepository = employeeRepository;
        }
        public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var result = await employeeRepository.CheckEmployeeExists(request.Email);
            if(result!=null)
            {
                result.Password=passwordHasher.HashPassword(result,request.NewPassword); 
                await employeeRepository.UpdateAsync(result);
                return true;
            }
            return false;
        }
    }
}
