using Employee_TravelBooking.Domain;

namespace Employee_TravelBooking.Application.Contracts.Persistence
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<List<Employee>> GetEmployeesByManagerIdAsync(int managerId);
        Task<bool> CheckEmailExistsAsync(string email);
        Task<Employee> CheckEmployeeExists(string email);
        Task<Employee> getEmployeeByIdWithDepartment(int employeeId);
        Task<Employee> CheckEmployeeExists(string email,string password);

        Task<bool> UpdateSubordinates(int newManagerId, int oldManagerId);
        Task<List<Employee>> GetAllManagers();
    }
}
