using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, Unit>
    {
        private readonly IMapper mapper;
        private readonly IEmployeeRepository employeeRepository;

        public DeleteEmployeeCommandHandler(IMapper mapper,IEmployeeRepository employeeRepository)
        {
            this.mapper = mapper;
            this.employeeRepository = employeeRepository;
        }
        public async Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employeeToDelete = await employeeRepository.GetByIdAsync(request.Id);
            if (employeeToDelete == null)
            {
                throw new NotFoundException(nameof(Employee), request.Id);
            }
            await employeeRepository.DeleteAsync(employeeToDelete);
            return Unit.Value;
        }
    }
}
