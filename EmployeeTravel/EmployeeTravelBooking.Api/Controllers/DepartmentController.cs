using Employee_TravelBooking.Application.Features.Department.Commands.CreateDepartment;
using Employee_TravelBooking.Application.Features.Department.Commands.DeleteDepartment;
using Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartment;
using Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartmentId;
using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using Employee_TravelBooking.Application.Features.Department.Queries.GetDepartment;
using EmployeeTravelManagement.Persistence.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTravelBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IMediator mediator;

        public DepartmentController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("GetAllDepartments")]
        public async Task<IActionResult> get()
        {
            var departments=await mediator.Send(new GetAllDeptQuery());
            return Ok(departments);
        }


        //API FOR GETTING THE DEPARTMENT BY ID
        [HttpGet("GetDepartmentById/{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department = await mediator.Send(new GetDepartmentQuery { Id=id});
            return Ok(department);
        }

        [HttpPost("CreateDepartment")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> create([FromBody] CreateDepartmentCommand department)
        {
            await mediator.Send(department);
            return Ok(new {message="Department Created Successfully"});
        }

        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [HttpPut("UpdateDepartment/{id}")]
        public async Task<IActionResult> update(int id, [FromBody] UpdateDepartmentCommand updateDepartmentCommand)
        {
            if (id != updateDepartmentCommand.Id)
            {
                return BadRequest();
            }
            await mediator.Send(updateDepartmentCommand);
            return NoContent();
        }


        [HttpDelete("DeleteDepartment/{id}")]
        public async Task<IActionResult> delete(int id)
        {
            await mediator.Send(new DeleteDepartmentCommand() { Id=id});
            return NoContent();
        }

        //API FOR UPDATING THE DEPARTMENT FOR THE EMPLOYEES WHILE DELETING
        [HttpPut("UpdateDepartmentForEmployees")]
        public async Task<IActionResult> UpdateDepartmentForEmployees(UpdateDepartmentIdCommand updateDepartmentIdCommand)
        {
            await mediator.Send(updateDepartmentIdCommand);
            return NoContent();
        }
    }
}
