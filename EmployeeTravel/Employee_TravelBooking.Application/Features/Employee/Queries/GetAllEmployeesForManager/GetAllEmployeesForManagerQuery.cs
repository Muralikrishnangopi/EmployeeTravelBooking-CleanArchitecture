using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployeesForManager
{
    public class GetAllEmployeesForManagerQuery : IRequest<List<EmployeeDto>>
    {
        public int Id { get; set; }
    }
}
