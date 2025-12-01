using Employee_TravelBooking.Domain;

namespace Employee_TravelBooking.Application.Contracts.Persistence
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        Task<bool> checkDepartmentExists(string name);
        Task<bool> updateDepartmentForEmployees(int oldDeptId, int newDeptId);

    }
}
