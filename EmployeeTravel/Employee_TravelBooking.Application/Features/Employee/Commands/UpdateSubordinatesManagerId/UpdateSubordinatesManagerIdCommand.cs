using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Commands.UpdateSubordinatesManagerId
{
    public class UpdateSubordinatesManagerIdCommand:IRequest<bool>
    {
        public int NewManagerId { get; set; }
        public int OldManagerId { get; set; }
    }
}
