using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Queries.GetDepartment
{
    public class GetDepartmentQuery:IRequest<DepartmentDto>
    {
        public int Id { get; set; }
    }
}
