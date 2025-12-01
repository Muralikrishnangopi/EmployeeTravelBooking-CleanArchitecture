
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;


namespace Employee_TravelBookin.Tests.MockData
{
    public class AdminControllerMockData
    {
        public static List<EmployeeDto> getSampleData()
        {
            return new List<EmployeeDto>
            {
                new EmployeeDto() {Id=1,Email="mk@m.com",FullName="Murali",PhoneNumber="6381404211",Role="Manager",DepartmentId=1 },
                new EmployeeDto() {Id=2,Email="Anil@m.com",FullName="Gopi",PhoneNumber="6381404212",Role="Manager",DepartmentId=1 }
            };
        }

        public static EmployeeDto getAdminDto(int id)
        {
            return new EmployeeDto() { Id = id, Email = "mk@m.com", PhoneNumber = "6381404211", Role = "Admin", DepartmentId = 1 };
        }
    }
}
