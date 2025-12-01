using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using Employee_TravelBooking.Domain;
using EmployeeTravelManagement.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTravelManagement.Persistence.Repositories
{
    public class TravelRequestRepository : GenericRepository<TravelRequest>, ITravelRequestRepository
    {
        public TravelRequestRepository(EmployeeTravelBookingDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<TravelRequest>> GetTravelRequestsByEmployeeIdAsync(int employeeId)
        {
            var travelRequests =await  _context.travelRequests.Include(travel => travel.Employee).Where(travel => travel.EmployeeId == employeeId).ToListAsync();
            return travelRequests;
        }

        public async Task<List<TravelRequest>> GetTravelRequestByManagerIdAsync(int managerId)
        {
            var travelRequests = await _context.travelRequests.Include(travel => travel.Employee).Where(travel => travel.ManagerId == managerId && travel.Status == "Pending").ToListAsync();
            Console.WriteLine($"Found {travelRequests.Count} pending requests for manager {managerId}");
            return travelRequests;
        }
        public async Task<List<TravelRequest>> GetNonPendingRequestForManager(int ManagerId)
        {
            var result =await  _context.travelRequests.Include(travel => travel.Employee)
               .Where(travel => travel!.ManagerId == ManagerId && travel.Status != "Pending")
               .ToListAsync();

            return result;
        }

    }
}
