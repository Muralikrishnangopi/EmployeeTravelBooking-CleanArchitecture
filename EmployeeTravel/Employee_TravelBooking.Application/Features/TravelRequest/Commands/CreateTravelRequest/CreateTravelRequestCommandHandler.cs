using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Commands.CreateTravelRequest
{
    public class CreateTravelRequestCommandHandler : IRequestHandler<CreateTravelRequestCommand, int>
    {
        private readonly IMapper mapper;
        private readonly ITravelRequestRepository travelRequestRepository;
        private readonly IEmployeeRepository employeeRepository;

        public CreateTravelRequestCommandHandler(IMapper mapper,ITravelRequestRepository travelRequestRepository,IEmployeeRepository employeeRepository)
        {
            this.mapper = mapper;
            this.travelRequestRepository = travelRequestRepository;
            this.employeeRepository = employeeRepository;
        }
        public async Task<int> Handle(CreateTravelRequestCommand request, CancellationToken cancellationToken)
        {
            request.Status = "Pending";
            var employee=await employeeRepository.GetByIdAsync(request.EmployeeId);
            request.ManagerId=employee.ManagerId;
            var travelRequest = mapper.Map<Domain.TravelRequest>(request);
            await travelRequestRepository.CreateAsync(travelRequest);
            return travelRequest.Id;
        }
    }
}
