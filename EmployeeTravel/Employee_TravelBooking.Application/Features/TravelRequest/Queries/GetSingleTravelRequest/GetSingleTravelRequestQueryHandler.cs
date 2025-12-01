using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetSingleTravelRequest
{
    public class GetSingleTravelRequestQueryHandler : IRequestHandler<GetSingleTravelRequestQuery, TravelRequestDto>
    {
        private readonly ITravelRequestRepository travelRequestRepository;
        private readonly IMapper mapper;

        public GetSingleTravelRequestQueryHandler(ITravelRequestRepository travelRequestRepository,IMapper mapper)
        {

            this.travelRequestRepository = travelRequestRepository;
            this.mapper = mapper;
        }
        public async Task<TravelRequestDto> Handle(GetSingleTravelRequestQuery request, CancellationToken cancellationToken)
        {
            var result=await travelRequestRepository.GetByIdAsync(request.TravelId);
            var Travel=mapper.Map<TravelRequestDto>(result);
            return Travel;  
        }
    }
}
