using Employee_TravelBooking.Application.Features.Department.Commands.CreateDepartment;
using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.MockData
{
    public class DepartmentControllerMockData
    {
        public static List<DepartmentDto> getAllDeptMockData()
        {
            return new List<DepartmentDto>
            {
                new DepartmentDto(){Id=1,Name="Hr"},
                new DepartmentDto(){Id=2,Name="Dotnet"},
                new DepartmentDto(){Id=3,Name="Java"},
            };
        }

        public static CreateDepartmentCommand createDeptMockData()
        {
            return new CreateDepartmentCommand() { Name="Hr"};
        }
    }
}
