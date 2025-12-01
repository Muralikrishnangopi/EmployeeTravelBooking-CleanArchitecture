using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment
{
    public class GetAllDeptQueryHandler : IRequestHandler<GetAllDeptQuery, List<DepartmentDto>>
    {
        private readonly IMapper mapper;
        private readonly IDepartmentRepository departmentRepository;

        public GetAllDeptQueryHandler(IMapper mapper,IDepartmentRepository departmentRepository)
        {
            this.mapper = mapper;
            this.departmentRepository = departmentRepository;
        }
        public async  Task<List<DepartmentDto>> Handle(GetAllDeptQuery request, CancellationToken cancellationToken)
        {
            var departments =await departmentRepository.GetAllAsync();
            var result=mapper.Map<List<DepartmentDto>>(departments);
            return result.Skip(2).ToList();
        }
    }
}
