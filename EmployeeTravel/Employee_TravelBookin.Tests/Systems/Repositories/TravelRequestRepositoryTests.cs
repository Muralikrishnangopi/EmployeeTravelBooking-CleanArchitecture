using Employee_TravelBooking.Domain;
using EmployeeTravelManagement.Persistence.Data;
using EmployeeTravelManagement.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;


namespace Employee_TravelBookin.Tests.Systems.Repositories
{
    public class TravelRequestRepositoryTests
    {
        private readonly EmployeeTravelBookingDbContext _context;
        private readonly TravelRequestRepository _repository;

        public TravelRequestRepositoryTests()
        {
            // Set up an in-memory database for testing
            var options = new DbContextOptionsBuilder<EmployeeTravelBookingDbContext>()
                .UseInMemoryDatabase(databaseName: "TravelRequestTestDb" + Guid.NewGuid())
                .Options;

            _context = new EmployeeTravelBookingDbContext(options);
            _repository = new TravelRequestRepository(_context);
        }

        [Fact]
        public async Task GetTravelRequestsByEmployeeIdAsync_ShouldReturnTravelRequests_WhenEmployeeHasRequests()
        {
            // Arrange
            var employeeId = 1;
            var travelRequest1 = new TravelRequest { Id = 1, EmployeeId = employeeId, Status = "Pending" };
            var travelRequest2 = new TravelRequest { Id = 2, EmployeeId = employeeId, Status = "Approved" };
            var employee = new Employee { Id = employeeId, FullName = "John Doe" };

            await _context.employees.AddAsync(employee);
            await _context.travelRequests.AddRangeAsync(travelRequest1, travelRequest2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetTravelRequestsByEmployeeIdAsync(employeeId);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, tr => tr.Id == 1 && tr.EmployeeId == employeeId);
            Assert.Contains(result, tr => tr.Id == 2 && tr.EmployeeId == employeeId);
        }

        [Fact]
        public async Task GetTravelRequestByManagerIdAsync_ShouldReturnPendingRequests_WhenManagerHasRequests()
        {
            // Arrange
            var managerId = 1;
            var travelRequest1 = new TravelRequest { Id = 1,EmployeeId=1, ManagerId = managerId, Status = "Pending" };
            var travelRequest2 = new TravelRequest { Id = 2,EmployeeId=2, ManagerId = managerId, Status = "Approved" };
            var employee1 = new Employee { Id = 1, FullName = "John Doe" };
            var employee2 = new Employee { Id = 2, FullName = "Jane Doe" };

            await _context.employees.AddRangeAsync(employee1, employee2);
            await _context.travelRequests.AddRangeAsync(travelRequest1, travelRequest2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetTravelRequestByManagerIdAsync(managerId);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);  // Ensure the result is not empty
            Assert.Equal("Pending", result[0].Status);
            Assert.Equal(managerId, result[0].ManagerId);
        }

        [Fact]
        public async Task GetNonPendingRequestForManager_ShouldReturnNonPendingRequests_WhenManagerHasRequests()
        {
            // Arrange
            var managerId = 1;
            var travelRequest1 = new TravelRequest { Id = 1,EmployeeId=1, ManagerId = managerId, Status = "Pending" };
            var travelRequest2 = new TravelRequest { Id = 2,EmployeeId=2, ManagerId = managerId, Status = "Approved" };
            var employee1 = new Employee { Id = 1, FullName = "John Doe" };
            var employee2 = new Employee { Id = 2, FullName = "Jane Doe" };

            await _context.employees.AddRangeAsync(employee1, employee2);
            await _context.travelRequests.AddRangeAsync(travelRequest1, travelRequest2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetNonPendingRequestForManager(managerId);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);  // Ensure the result is not empty
            Assert.Equal("Approved", result[0].Status);  // Assert a non-pending status
            Assert.Equal(managerId, result[0].ManagerId);
        
            Assert.DoesNotContain(result, tr => tr.Status == "Pending");
        }

        [Fact]
        public async Task GetTravelRequestsByEmployeeIdAsync_ShouldReturnEmptyList_WhenNoRequestsExist()
        {
            // Arrange
            var employeeId = 1;

            // Act
            var result = await _repository.GetTravelRequestsByEmployeeIdAsync(employeeId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetTravelRequestByManagerIdAsync_ShouldReturnEmptyList_WhenNoPendingRequestsExist()
        {
            // Arrange
            var managerId = 1;
            var travelRequest = new TravelRequest { Id = 1, ManagerId = managerId, Status = "Approved" };
            var employee = new Employee { Id = 1, FullName = "John Doe" };

            await _context.employees.AddAsync(employee);
            await _context.travelRequests.AddAsync(travelRequest);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetTravelRequestByManagerIdAsync(managerId);

            // Assert
            Assert.Empty(result); // No "Pending" requests
        }
    }
}