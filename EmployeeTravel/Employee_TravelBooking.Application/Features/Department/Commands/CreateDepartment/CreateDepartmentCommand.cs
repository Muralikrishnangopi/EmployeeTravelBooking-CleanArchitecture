using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Commands.CreateDepartment
{
    public class CreateDepartmentCommand:IRequest<Unit>
    {
        public string Name { get; set; }
    }
}
