using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForEmployee
{
    public class GetAllTravelRequestForEmployeeQueryHandler : IRequestHandler<GetAllTravelRequestForEmployeeQuery, List<TravelRequestDto>>
    {
        private readonly IMapper mapper;
        private readonly ITravelRequestRepository travelRequestRepository;

        public GetAllTravelRequestForEmployeeQueryHandler(IMapper mapper,ITravelRequestRepository travelRequestRepository)
        {
            this.mapper = mapper;
            this.travelRequestRepository = travelRequestRepository;
        }
        public async Task<List<TravelRequestDto>> Handle(GetAllTravelRequestForEmployeeQuery request, CancellationToken cancellationToken)
        {
            var result=await travelRequestRepository.GetTravelRequestsByEmployeeIdAsync(request.Id);
            var TravelRequests = mapper.Map<List<TravelRequestDto>>(result);
            return TravelRequests;
        }
    }
}
