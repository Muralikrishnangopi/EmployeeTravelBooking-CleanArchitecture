using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Domain.Common;
using EmployeeTravelManagement.Persistence.Data;
using Microsoft.EntityFrameworkCore;



namespace EmployeeTravelManagement.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly EmployeeTravelBookingDbContext _context;

        public GenericRepository(EmployeeTravelBookingDbContext bookingDbContext)
        {
            this._context = bookingDbContext;
        }
        public async Task CreateAsync(T Entity)
        {
            _context.Add(Entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T Entity)
        {
            _context.Remove(Entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(T Entity)
        {
            _context.Update(Entity);
            await _context.SaveChangesAsync();
        }
    }
}
