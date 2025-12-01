using Employee_TravelBooking.Application.Features.TravelRequest.Commands.CreateTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.DeleteTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.UpdateTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForEmployee;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForManager;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetNonPendingList;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetSingleTravelRequest;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTravelBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TravelRequestController : ControllerBase
    {
        private readonly IMediator mediator;

        public TravelRequestController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        //API FOR GETTING THE REQUEST FOR MANAGER

        [HttpGet("GetRequestByManagerId/{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> get(int id)
        {
            var travelRequests = await mediator.Send(new GetAllTravelRequestForManagerQuery() { Id = id });
            return Ok(travelRequests);
        }

        //API FOR GETTING THE TRAVEL REQUEST FOR SPECIFIC EMPLOYEE..

        [HttpGet("GetRequestByEmployeeId/{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> getEmployeeTravelRequest(int id)
        {
           var travelRequest=await mediator.Send(new GetAllTravelRequestForEmployeeQuery() { Id = id });
            return Ok(travelRequest);
        }

        //API FOR GETTING THE SINGLE TRAVEL REQUEST
        [HttpGet("GetSingleTravelRequestById/{travelId}")]
        public async Task<IActionResult> GetById(int travelId)
        {
            return Ok(await mediator.Send(new GetSingleTravelRequestQuery { TravelId=travelId}));
        }
        [HttpPost("CreateTravelRequest")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> create([FromBody] CreateTravelRequestCommand travelRequestCommand)
        {
            var response=await mediator.Send(travelRequestCommand);
            return Ok(response);
        }

        [HttpPut("UpdateTravelStatus/{id}")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> update(int id, [FromBody] UpdateTravelRequestCommand updateTravelRequest)
        {
            if(id!=updateTravelRequest.TravelId)
            {
                return BadRequest(new { Message = "NotFound" });
            }
            await mediator.Send(updateTravelRequest);
            return NoContent();
        }

        [HttpDelete("DeleteTravelRequest/{id}")]
        public async Task<IActionResult> delete(int id)
        {
            await mediator.Send(new DeleteTravelRequestCommand() { Id = id });  
            return NoContent();
        }


        //API FOR GETTING THE NON PENDING TRAVEL REQUESTS 
        [HttpGet("GetNonPendingList/{id}")]
        public async Task<IActionResult> GetNonPendingList(int id)
        {
            //GETTING THE TRAVEL REQUESTS AND CREATE A ANONYMOUS OBJECT 
            var TravelList =await mediator.Send(new GetNonPendingListQuery { ManagerId = id });

            if (TravelList.Any())
            {
                return Ok(TravelList);
            }
            return NotFound("No travel details available");
        }
    }
}
