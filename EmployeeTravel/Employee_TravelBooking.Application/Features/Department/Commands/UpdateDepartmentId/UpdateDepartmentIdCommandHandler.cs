using Employee_TravelBooking.Application.Contracts.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartmentId
{
    public class UpdateDepartmentIdCommandHandler : IRequestHandler<UpdateDepartmentIdCommand, Unit>
    {
        private readonly IDepartmentRepository departmentRepository;

        public UpdateDepartmentIdCommandHandler(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }
        public async Task<Unit> Handle(UpdateDepartmentIdCommand request, CancellationToken cancellationToken)
        {
            await departmentRepository.updateDepartmentForEmployees(request.OldDepartmentId, request.NewDepartmentId);
            return Unit.Value;
        }
    }
}
