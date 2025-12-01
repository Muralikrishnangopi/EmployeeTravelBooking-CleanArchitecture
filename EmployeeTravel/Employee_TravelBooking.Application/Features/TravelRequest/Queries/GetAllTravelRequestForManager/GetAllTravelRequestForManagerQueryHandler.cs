using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForManager;
using MediatR;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest
{
    public class GetAllTravelRequestForManagerQueryHanlder : IRequestHandler<GetAllTravelRequestForManagerQuery, List<TravelRequestForManagerDto>>
    {
        private readonly ITravelRequestRepository travelRequestRepository;

        public GetAllTravelRequestForManagerQueryHanlder(ITravelRequestRepository travelRequestRepository)
        {
            this.travelRequestRepository = travelRequestRepository;
        }
        public async Task<List<TravelRequestForManagerDto>> Handle(GetAllTravelRequestForManagerQuery request, CancellationToken cancellationToken)
        {
            var employees = await travelRequestRepository.GetTravelRequestByManagerIdAsync(request.Id);

            // Step 2: Map to TravelRequestForManagerDto
            var result = employees
                .Select(travel => new TravelRequestForManagerDto
                {
                    FullName = travel.Employee!.FullName,
                    Id = travel.Id,
                    StartDate = travel.StartDate,
                    EndDate = travel.EndDate,
                    Origin = travel.Origin,
                    Destination = travel.Destination,
                    Purpose = travel.Purpose,
                    Status = travel.Status,
                    Client = travel.Client,
                    Comments = travel.Comments,
                    ApprovedDate = travel.ApprovedDate,
                    TravelIn = travel.TravelIn
                }).ToList();
              
            return result;
        }
    }
}
