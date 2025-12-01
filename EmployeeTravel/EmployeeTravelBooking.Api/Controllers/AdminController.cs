using Employee_TravelBooking.Application.Features.Admin.Queries.GetAllManagers;
using Employee_TravelBooking.Application.Features.Employee.Commands.CreateEmployee;
using Employee_TravelBooking.Application.Features.Employee.Commands.DeleteEmployee;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTravelBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IMediator mediator;

        public AdminController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        // POST api/<EmployeeController>
        [HttpPost("AddEmployee")]
        public async Task<IActionResult> Post([FromBody] CreateEmployeeCommand Employee)
        {
            var response = await mediator.Send(Employee);
            return Ok(response);
        }


        //API FOR GETTING THE MANAGERS ALONE
        [HttpGet("GetAllManagers")]
        public async Task<IActionResult> GetAllManagers()
        {
            var managers = await mediator.Send(new GetAllManagersQuery());
            return Ok(managers);
        }

        // DELETE api/<EmployeeController>/5
        [HttpDelete("DeleteEmployee/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await mediator.Send(new DeleteEmployeeCommand() { Id = id });
            return NoContent();
        }
    }
}
