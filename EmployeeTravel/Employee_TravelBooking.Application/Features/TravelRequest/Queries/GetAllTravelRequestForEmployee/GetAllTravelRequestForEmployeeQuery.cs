using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForEmployee
{
    public class GetAllTravelRequestForEmployeeQuery:IRequest<List<TravelRequestDto>>
    {
        public int Id {  get; set; }
    }
}
