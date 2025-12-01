using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Admin.Queries.GetAllManagers
{
    public class GetAllManagersQuery:IRequest<List<EmployeeDto>>
    {

    }
}
