using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Domain;
using EmployeeTravelManagement.Persistence.Data;
using Microsoft.EntityFrameworkCore;


namespace EmployeeTravelManagement.Persistence.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(EmployeeTravelBookingDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<bool> checkDepartmentExists(string name)
        {
            var result=await _context.departments.FirstOrDefaultAsync(x=>x.Name == name);
            return result==null? false : true ;
        }

        public async Task<bool> updateDepartmentForEmployees(int oldDeptId, int newDeptId)
        {
            var subordinates = _context.employees
                   .Where(e => e.DepartmentId == oldDeptId)
                   .ToList();

            if (!subordinates.Any())
            {
                return false;
            }

            // Update the managerId for all subordinates
            foreach (var subordinate in subordinates)
            {
                subordinate.DepartmentId = newDeptId;
                _context.employees.Update(subordinate);
            }

            // Save the changes to the database
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
