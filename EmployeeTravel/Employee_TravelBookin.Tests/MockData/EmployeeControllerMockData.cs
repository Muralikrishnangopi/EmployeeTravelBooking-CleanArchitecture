using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.MockData
{
    public class EmployeeControllerMockData
    {
        public static List<EmployeeDto> getMockData()
        {
            return new List<EmployeeDto>
            {
                new EmployeeDto{Id=1,Email="mkmurali2019@gmail.com",FullName="Muralikrishnan M",Role="Manager",DepartmentId=1},
                new EmployeeDto{Id=2,Email="mk2019@gmail.com",FullName="Murali M",Role="Manager",DepartmentId=1},
                new EmployeeDto{Id=3,Email="mkmuralimk2019@gmail.com",FullName="Muralikrish M",Role="Employee",DepartmentId=2},
            };
        }

        public static EmployeeDto getMockData2(int Id)
        {
            return new EmployeeDto { Id = Id, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1 };
        }
    }
}
