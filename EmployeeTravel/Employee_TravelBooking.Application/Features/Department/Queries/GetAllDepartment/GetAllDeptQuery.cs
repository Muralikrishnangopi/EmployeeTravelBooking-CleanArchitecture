using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment
{
    public class GetAllDeptQuery : IRequest<List<DepartmentDto>>
    {
    }
}
