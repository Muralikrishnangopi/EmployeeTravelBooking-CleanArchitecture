using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using Employee_TravelBooking.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Commands.DeleteDepartment
{
    public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Unit>
    {
        private readonly IDepartmentRepository departmentRepository;

        public DeleteDepartmentCommandHandler(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }
        public async Task<Unit> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
        {
            var deptToDelete = await departmentRepository.GetByIdAsync(request.Id);
            if (deptToDelete == null)
            {
                throw new NotFoundException(nameof(Department),request.Id);
            }
            await departmentRepository.DeleteAsync(deptToDelete);
            return Unit.Value;
        }
    }
}
