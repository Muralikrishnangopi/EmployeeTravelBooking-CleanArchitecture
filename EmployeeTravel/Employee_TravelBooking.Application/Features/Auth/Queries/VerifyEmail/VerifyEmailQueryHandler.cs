using Employee_TravelBooking.Application.Contracts.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Auth.Queries.VerifyEmail
{
    public class VerifyEmailQueryHandler : IRequestHandler<VerifyEmailQuery, bool>
    {
        private readonly IEmployeeRepository employeeRepository;

        public VerifyEmailQueryHandler(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }
        public async Task<bool> Handle(VerifyEmailQuery request, CancellationToken cancellationToken)
        {
            var res=await employeeRepository.CheckEmailExistsAsync(request.Email);
            return res;
        }
    }
}
