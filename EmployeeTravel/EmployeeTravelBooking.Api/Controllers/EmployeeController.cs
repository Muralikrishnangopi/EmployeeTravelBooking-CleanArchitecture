using Employee_TravelBooking.Application.Features.Employee.Commands.UpdateEmployee;
using Employee_TravelBooking.Application.Features.Employee.Commands.UpdateSubordinatesManagerId;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployeesForManager;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetEmployee;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EmployeeTravelBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator mediator;

        public EmployeeController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        // GET: api/<EmployeeController>
        [HttpGet("GetAllEmployees")]
        public async Task<IActionResult> getAllEmployees()
        {
            var employees=await mediator.Send(new GetEmployeesQuery());
            var result=employees.Skip(1).ToList();
            return Ok(result);
        }

        // GET api/<EmployeeController>/5
        [HttpGet("GetEmployeesById/{id}")]
        public async Task<IActionResult>  Get(int id)
        {
            var employee =await mediator.Send(new GetEmployeeQuery() { Id=id});
            return Ok(employee);
        }

        // PUT api/<EmployeeController>/5
        [HttpPut("UpdateEmployee/{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateEmployeeCommand Employee)
        {
            if(id!=Employee.Id)
            {
                return BadRequest(new { message = "Admin Not Found" });
            }
            await mediator.Send(Employee);
            return NoContent();
        }

      

        [HttpGet("GetSubordinates/{id}")]
        public async Task<IActionResult> getAction(int id)
        {
            var result =await mediator.Send(new GetAllEmployeesForManagerQuery() { Id=id});   
            return Ok(result);
        }


        //API FOR UPDATING THE MANAGER WHILE DELETING
        [HttpPut("UpdateManagerForSubordinates")]

        public async Task<IActionResult> updateSubordinates([FromBody] UpdateSubordinatesManagerIdCommand updateSubordinate)
        {
            //METHOD FOR UPDATING THE MANAGER WHILE DELETING
            bool result =await mediator.Send(updateSubordinate);
            if (result)
            {
                return Ok(new { message = "updated Successfullly" });
            }
            return BadRequest(new {message="Something Went Wrong"});
        }
    }
}
