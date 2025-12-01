using Employee_TravelBooking.Application.Contracts.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetNonPendingList
{
    public class GetNonPendingListQueryHandler : IRequestHandler<GetNonPendingListQuery, List<NonPendingListDto>>
    {
        private readonly ITravelRequestRepository travelRequestRepository;

        public GetNonPendingListQueryHandler(ITravelRequestRepository travelRequestRepository)
        {
            this.travelRequestRepository = travelRequestRepository;
        }
        public async  Task<List<NonPendingListDto>> Handle(GetNonPendingListQuery request, CancellationToken cancellationToken)
        {
            var TravelRequest=await travelRequestRepository.GetNonPendingRequestForManager(request.ManagerId);
            var result=TravelRequest.Select(travel => new NonPendingListDto{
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
                TripType = travel.TripType,
                BusinessImpact = travel.BusinessImpact,
                EmployeeId = travel.EmployeeId,
                TravelIn = travel.TravelIn
            }).ToList();

            return result;
        }
    }
}
