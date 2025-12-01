using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Commands.UpdateTravelRequest
{
    public class UpdateTravelRequestCommand:IRequest<int>
    {
        public int TravelId { get; set; }

        public string? Comments { get; set; }

        public string? status { get; set; }
    }
}
