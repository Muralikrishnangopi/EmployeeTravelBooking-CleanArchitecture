using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForManager
{
    public class GetAllTravelRequestForManagerQuery:IRequest<List<TravelRequestForManagerDto>>
    {
        public int Id { get; set; } 
    }
}
