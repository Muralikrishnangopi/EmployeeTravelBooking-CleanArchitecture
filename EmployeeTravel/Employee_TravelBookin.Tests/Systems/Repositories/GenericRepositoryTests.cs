using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Domain;
using Employee_TravelBooking.Domain.Common;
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
    public class GenericRepositoryTests : IDisposable
    {
        private readonly EmployeeTravelBookingDbContext employeeTravelBookingDbContext;
        protected readonly IGenericRepository<Employee> _repository;

        public GenericRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<EmployeeTravelBookingDbContext>()
           .UseInMemoryDatabase(databaseName: "TestDatabase_" + Guid.NewGuid())
            .Options;

            employeeTravelBookingDbContext = new EmployeeTravelBookingDbContext(options);
            _repository = new GenericRepository<Employee>(employeeTravelBookingDbContext);

            employeeTravelBookingDbContext.Database.EnsureCreated();
        }

        [Fact]

        public async Task createAsyncShouldReturn200()
        {
            //ARRANGE

            var entity=new Employee() { Id=1};
            await _repository.CreateAsync(entity);
            //ACT

            var result=await _repository.GetByIdAsync(entity.Id);

            //ASSERT

            Assert.NotNull(result);
            Assert.Equal(entity.Id, result.Id);

        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveEntityFromDb()
        {
            // Arrange
            var entity = new Employee { Id = 1, FullName = "John Doe", Role = "Manager" };
            await _repository.CreateAsync(entity); // Add entity to the database

            // Act
            await _repository.DeleteAsync(entity);
            var result = await _repository.GetByIdAsync(entity.Id);

            // Assert
            Assert.Null(result); // Entity should be removed from the database
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllEntities()
        {
            // Arrange
            var entity1 = new Employee { Id = 1, FullName = "John Doe", Role = "Manager" };
            var entity2 = new Employee { Id = 2, FullName = "Jane Smith", Role = "Manager" };
            await _repository.CreateAsync(entity1);
            await _repository.CreateAsync(entity2);

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count); // There should be two entities in the database
            Assert.Contains(result, e => e.Id == entity1.Id);
            Assert.Contains(result, e => e.Id == entity2.Id);
        }

        [Fact]
        public async Task GetByIdAsyncShouldReturn_200()
        {
            //ARRANGE

            var entity = new Employee { Id = 1, FullName = "Murali", Role = "Manager" };
            await _repository.CreateAsync(entity);

            //ACT

            var result=await _repository.GetByIdAsync(entity.Id);

            //ASSERT

            Assert.NotNull(result);
            Assert.Equal(entity.Id, result.Id);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateEntityInDb()
        {
            // Arrange
            var entity = new Employee { Id = 1, FullName = "John Doe", Role = "Developer" };
            await _repository.CreateAsync(entity);

            // Act
            entity.FullName = "John Updated";
            await _repository.UpdateAsync(entity);
            var result = await _repository.GetByIdAsync(entity.Id);

            // Assert
            Assert.NotNull(result); // Ensure the entity was found
            Assert.Equal("John Updated", result.FullName); // Ensure the name was updated
        }

        public void Dispose()
        {
            employeeTravelBookingDbContext.Database.EnsureDeleted();
            employeeTravelBookingDbContext.Dispose();
        }
    }
}
