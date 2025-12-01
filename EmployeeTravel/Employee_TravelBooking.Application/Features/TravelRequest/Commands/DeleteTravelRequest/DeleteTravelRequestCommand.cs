using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Commands.DeleteTravelRequest
{
    public class DeleteTravelRequestCommand:IRequest<Unit>
    {
        public int Id { get; set; }
    }
}
