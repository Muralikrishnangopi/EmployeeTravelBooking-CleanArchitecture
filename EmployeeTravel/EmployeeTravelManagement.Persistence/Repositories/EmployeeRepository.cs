using Azure.Core;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Domain;
using EmployeeTravelManagement.Persistence.Data;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace EmployeeTravelManagement.Persistence.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        private PasswordHasher<Employee> PasswordHasher;
        public EmployeeRepository(EmployeeTravelBookingDbContext dbContext) : base(dbContext)
        {
            PasswordHasher= new PasswordHasher<Employee>();
        }

        public async Task<Employee> CheckEmployeeExists(string email)
        {
            return await _context.employees.FirstOrDefaultAsync(x=>x.Email == email!);
        }
        public Task<bool> CheckEmailExistsAsync(string email)
        {
            return (_context.employees.AnyAsync(x => x.Email == email));
        }

        public async Task<Employee> CheckEmployeeExists(string email,string password)
        {
            var employees= await _context.employees.FirstOrDefaultAsync(x => x.Email == email);
            if (employees == null) 
            {
                return null!;
            }
            var result=PasswordHasher.VerifyHashedPassword(employees,employees.Password,password);
            if(result==PasswordVerificationResult.Success)
            {
                return employees;
            }
            return null!;
        }

        public async Task<Employee> getEmployeeByIdWithDepartment(int employeeId)
        {
           return await  _context.employees.Include(e => e.Department).FirstOrDefaultAsync(x=>x.Id==employeeId);
        }

        public async Task<List<Employee>> GetEmployeesByManagerIdAsync(int managerId)
        {
            var employees = await _context.employees
            .Where(e => e.ManagerId == managerId)  // Filter employees by ManagerId
             .Include(e => e.TravelRequests)  // Include travel requests
             .ToListAsync();
            return employees;
        }

        public async Task<bool> UpdateSubordinates(int newManagerId, int oldManagerId)
        {
            var subordinates = _context.employees
                    .Where(e => e.ManagerId == oldManagerId)
                    .ToList();

            if (!subordinates.Any())
            {
                return false;
            }

            // Update the managerId for all subordinates
            foreach (var subordinate in subordinates)
            {
                subordinate.ManagerId = newManagerId;
                _context.employees.Update(subordinate);
            }

            // Save the changes to the database
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Employee>> GetAllManagers()
        {
            return await _context.employees.Where(e => e.Role == "Manager").ToListAsync();
        }

    }
}
