using Employee_TravelBooking.Domain;
using EmployeeTravelManagement.Persistence.Data;
using EmployeeTravelManagement.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Repositories
{
    public class DepartmentRepositoryTests
    {
        private readonly EmployeeTravelBookingDbContext _context;
        private readonly DepartmentRepository _repository;

        public DepartmentRepositoryTests()
        {
            // Set up an in-memory database for testing
            var options = new DbContextOptionsBuilder<EmployeeTravelBookingDbContext>()
                .UseInMemoryDatabase(databaseName: "DepartmentTestDb"+ Guid.NewGuid())
                .Options;

            _context = new EmployeeTravelBookingDbContext(options);
            _repository = new DepartmentRepository(_context);
        }

        [Fact]
        public async Task CheckDepartmentExists_ShouldReturnTrue_WhenDepartmentExists()
        {
            // Arrange
            var department = new Department {Id=1, Name = "HR" };
            await _context.departments.AddAsync(department);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.checkDepartmentExists("HR");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CheckDepartmentExists_ShouldReturnFalse_WhenDepartmentDoesNotExist()
        {
            // Arrange - no departments in the database

            // Act
            var result = await _repository.checkDepartmentExists("Finance");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateDepartmentForEmployees_ShouldReturnTrue_WhenEmployeesAreUpdated()
        {
            // Arrange
            var oldDeptId = 1;
            var newDeptId = 2;
            var department1 = new Department { Id = oldDeptId, Name = "HR" };
            var department2 = new Department { Id = newDeptId, Name = "Finance" };

            // Create some employees in the HR department
            var employee1 = new Employee { Id = 1, FullName = "John", DepartmentId = oldDeptId };
            var employee2 = new Employee { Id = 2, FullName = "Jane", DepartmentId = oldDeptId };

            // Add departments and employees
            await _context.departments.AddRangeAsync(department1, department2);
            await _context.employees.AddRangeAsync(employee1, employee2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.updateDepartmentForEmployees(oldDeptId, newDeptId);

            // Assert
            Assert.True(result);

            // Verify that employees' department IDs were updated
            var updatedEmployee1 = await _context.employees.FindAsync(employee1.Id);
            var updatedEmployee2 = await _context.employees.FindAsync(employee2.Id);

            Assert.Equal(newDeptId, updatedEmployee1.DepartmentId);
            Assert.Equal(newDeptId, updatedEmployee2.DepartmentId);
        }

        [Fact]
        public async Task UpdateDepartmentForEmployees_ShouldReturnFalse_WhenNoEmployeesInDepartment()
        {
            // Arrange
            var oldDeptId = 1;
            var newDeptId = 2;
            var department1 = new Department { Id = oldDeptId, Name = "HR" };
            var department2 = new Department { Id = newDeptId, Name = "Finance" };

            // Add departments, but no employees
            await _context.departments.AddRangeAsync(department1, department2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.updateDepartmentForEmployees(oldDeptId, newDeptId);

            // Assert
            Assert.False(result);
        }
    }
}
