using Employee_TravelBooking.Application.Contracts.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Commands.UpdateSubordinatesManagerId
{
    public class UpdateSubordinatesManagerIdCommandHandler : IRequestHandler<UpdateSubordinatesManagerIdCommand, bool>
    {
        private readonly IEmployeeRepository employeeRepository;

        public UpdateSubordinatesManagerIdCommandHandler(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }
        public async Task<bool> Handle(UpdateSubordinatesManagerIdCommand request, CancellationToken cancellationToken)
        {
            var res = await employeeRepository.UpdateSubordinates(request.NewManagerId, request.OldManagerId);
            return res;
        }
    }
}
