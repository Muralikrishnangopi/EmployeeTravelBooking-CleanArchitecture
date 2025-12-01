using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartmentId
{
    public class UpdateDepartmentIdCommand:IRequest<Unit>
    {
        public int NewDepartmentId { get; set; }
        public int OldDepartmentId { get; set; }
    }
}
