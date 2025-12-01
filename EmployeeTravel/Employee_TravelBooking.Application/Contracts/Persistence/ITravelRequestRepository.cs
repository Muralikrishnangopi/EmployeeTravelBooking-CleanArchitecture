using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using Employee_TravelBooking.Domain;

namespace Employee_TravelBooking.Application.Contracts.Persistence
{
    public interface ITravelRequestRepository : IGenericRepository<TravelRequest>
    {
        Task<List<TravelRequest>> GetTravelRequestsByEmployeeIdAsync(int employeeId);

        Task<List<TravelRequest>> GetTravelRequestByManagerIdAsync(int managerId);
        Task<List<TravelRequest>> GetNonPendingRequestForManager(int managerId);
    }
}
