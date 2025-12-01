using Employee_TravelBooking.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeTravelManagement.Persistence.Data
{
    public class EmployeeTravelBookingDbContext:DbContext
    {
        public DbSet<Employee> employees { get; set; }
        public DbSet<TravelRequest> travelRequests { get; set; }    
        public DbSet<Department> departments { get; set; }
        public EmployeeTravelBookingDbContext(DbContextOptions<EmployeeTravelBookingDbContext> options):base(options)
        {

        }

       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Employee>().HasKey(s => new {s.})
            // Self-referencing relationship for Employee-Manager
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(e => e.Manager)
                .WithMany(e => e.Subordinates)  // No inverse navigation property from Manager to their subordinates
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);  // Optional: Set ManagerId to null if a manager is deleted

                // Configure the relationship between Employee and TravelRequest
                entity.HasMany(e => e.TravelRequests)
                      .WithOne(tr => tr.Employee)   // A travel request belongs to one employee
                      .HasForeignKey(tr => tr.EmployeeId);  // ForeignKey for TravelRequest.EmployeeId

                entity.HasOne(e => e.Department).WithMany(tr => tr.Employees).HasForeignKey(tr => tr.DepartmentId);
            });

            modelBuilder.Entity<TravelRequest>(entity =>
            {
                entity.HasOne(tr => tr.Employee)
                      .WithMany(e => e.TravelRequests)
                      .HasForeignKey(tr => tr.EmployeeId);
            }); // Cascade delete on ManagerId (if a manager is deleted, all their employees are deleted)
        }
    }
    
}
