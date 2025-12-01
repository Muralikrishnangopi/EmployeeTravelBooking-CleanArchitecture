using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetNonPendingList
{
    public class GetNonPendingListQuery:IRequest<List<NonPendingListDto>>
    {
        public int ManagerId { get; set; }
    }
}
