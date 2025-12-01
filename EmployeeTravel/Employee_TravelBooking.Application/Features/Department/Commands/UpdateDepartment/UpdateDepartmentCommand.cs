using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartment
{
    public class UpdateDepartmentCommand:IRequest<Unit>
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
