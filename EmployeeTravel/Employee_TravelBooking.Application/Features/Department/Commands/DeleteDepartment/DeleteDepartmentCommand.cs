using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Commands.DeleteDepartment
{
    public class DeleteDepartmentCommand:IRequest<Unit>
    {
        public int Id { get; set; }
    }
}
