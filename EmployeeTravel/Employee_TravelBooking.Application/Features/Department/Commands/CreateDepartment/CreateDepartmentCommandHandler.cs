using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Commands.CreateDepartment
{
    public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Unit>
    {
        private readonly IDepartmentRepository departmentRepository;
        private readonly IMapper mapper;

        public CreateDepartmentCommandHandler(IDepartmentRepository departmentRepository,IMapper mapper)
        {
            this.departmentRepository = departmentRepository;
            this.mapper = mapper;
        }

        public async Task<Unit> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var result =await  departmentRepository.checkDepartmentExists(request.Name);
            if (result)
            {
                throw new Exception("Department Already exists!!!");
            }
            var department = mapper.Map<Domain.Department>(request);
            await departmentRepository.CreateAsync(department);
            return Unit.Value;
        }
    }
}
