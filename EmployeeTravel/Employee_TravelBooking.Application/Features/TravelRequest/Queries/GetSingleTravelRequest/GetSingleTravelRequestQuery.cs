using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetSingleTravelRequest
{
    public class GetSingleTravelRequestQuery:IRequest<TravelRequestDto>
    {
        public int TravelId {  get; set; }
    }
}
