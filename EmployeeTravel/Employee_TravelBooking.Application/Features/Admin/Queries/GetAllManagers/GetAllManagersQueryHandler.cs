using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Admin.Queries.GetAllManagers
{
    public class GetAllManagersQueryHandler : IRequestHandler<GetAllManagersQuery, List<EmployeeDto>>
    {
        private readonly IMapper mapper;
        private readonly IEmployeeRepository emloyeeRepository;

        public GetAllManagersQueryHandler(IMapper mapper,IEmployeeRepository emloyeeRepository)
        {
            this.mapper = mapper;
            this.emloyeeRepository = emloyeeRepository;
        }
        public async Task<List<EmployeeDto>> Handle(GetAllManagersQuery request, CancellationToken cancellationToken)
        {
            var result = await emloyeeRepository.GetAllManagers();
            var employees=mapper.Map<List<EmployeeDto>>(result);
            return employees;
        }
    }
}
