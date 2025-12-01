using Employee_TravelBooking.Domain;
using EmployeeTravelManagement.Persistence.Data;
using EmployeeTravelManagement.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Repositories
{
    public class EmployeeRepositoryTests
    {
        private readonly EmployeeTravelBookingDbContext _context;
        private readonly EmployeeRepository _repository;

        public EmployeeRepositoryTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<EmployeeTravelBookingDbContext>()
                .UseInMemoryDatabase(databaseName: "EmployeeTestDb"+ Guid.NewGuid())
                .Options;

            _context = new EmployeeTravelBookingDbContext(options);
            _repository = new EmployeeRepository(_context);
        }

        [Fact]
        public async Task CheckEmployeeExists_ShouldReturnEmployee_WhenEmailExists()
        {
            // Arrange
            var email = "test@company.com";
            var employee = new Employee { Id = 1, Email = email, Password = "hashed_password" };
            await _context.employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.CheckEmployeeExists(email);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(email, result.Email);
        }

        [Fact]
        public async Task CheckEmailExists_ShouldReturnTrue_WhenEmailExists()
        {
            // Arrange
            var email = "test@company.com";
            var employee = new Employee { Id = 1, Email = email, Password = "hashed_password" };
            await _context.employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.CheckEmailExistsAsync(email);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CheckEmployeeExists_WithPassword_ShouldReturnEmployee_WhenValidPassword()
        {
            // Arrange
            var email = "test@company.com";
            var password = "Password123!";
            var passwordHasher = new PasswordHasher<Employee>();
            var hashedPassword = passwordHasher.HashPassword(null, password);

            var employee = new Employee { Id = 1, Email = email, Password = hashedPassword };
            await _context.employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.CheckEmployeeExists(email, password);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(email, result.Email);
        }

        [Fact]
        public async Task GetEmployeeByIdWithDepartment_ShouldReturnEmployeeWithDepartment()
        {
            // Arrange
            var employeeId = 1;
            var department = new Department { Id = 1, Name = "HR" };
            var employee = new Employee { Id = employeeId, Department = department };
            await _context.employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.getEmployeeByIdWithDepartment(employeeId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("HR", result.Department.Name);
        }

        [Fact]
        public async Task GetEmployeesByManagerId_ShouldReturnEmployees()
        {
            // Arrange
            var managerId = 1;
            var employees = new List<Employee>
            {
                new Employee { Id = 1, ManagerId = managerId },
                new Employee { Id = 2, ManagerId = managerId }
            };
            await _context.employees.AddRangeAsync(employees);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetEmployeesByManagerIdAsync(managerId);

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task UpdateSubordinates_ShouldReturnTrue_WhenSubordinatesUpdated()
        {
            // Arrange
            var newManagerId = 2;
            var oldManagerId = 1;
            var subordinates = new List<Employee>
            {
                new Employee { Id = 1, ManagerId = oldManagerId },
                new Employee { Id = 2, ManagerId = oldManagerId }
            };
            await _context.employees.AddRangeAsync(subordinates);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.UpdateSubordinates(newManagerId, oldManagerId);

            // Assert
            Assert.True(result);

            // Verify that manager ID is updated
            var updatedSubordinates = await _context.employees.Where(e => e.ManagerId == newManagerId).ToListAsync();
            Assert.Equal(2, updatedSubordinates.Count);
        }

        [Fact]
        public async Task GetAllManagers_ShouldReturnManagersList()
        {
            // Arrange
            var employees = new List<Employee>
            {
                new Employee { Id = 1, Role = "Manager" },
                new Employee { Id = 2, Role = "Manager" }
            };
            await _context.employees.AddRangeAsync(employees);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllManagers();

            // Assert
            Assert.Equal(2, result.Count);
        }
    }
}
