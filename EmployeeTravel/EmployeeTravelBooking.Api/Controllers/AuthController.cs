using AutoMapper;
using Employee_TravelBooking.Application.Features.Auth.Command.ChangePassword;
using Employee_TravelBooking.Application.Features.Auth.Command.ForgotPassword;
using Employee_TravelBooking.Application.Features.Auth.Command.Login;
using Employee_TravelBooking.Application.Features.Auth.Queries.VerifyEmail;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeTravelBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator mediator;

        public AuthController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("Login")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> login([FromBody] LoginCommand command)
        {
            if (command == null)
            {
                return BadRequest(new { Message = "User is not null" });
            }
            var response=await mediator.Send(new LoginCommand() { Email=command.Email,Password=command.Password});
            if(response==null)
            {
                return NotFound(new {message="Invalid Credentials"});
            }
            response.Token = createJwt(response.Id, response.FullName!, response.Role!);
            return Ok(response);
        }

        //API FOR CHANGING THE PASSWORD
        [HttpPut("ChangePassword")]

        public async Task<IActionResult> ChangePassword(ChangePasswordCommand changePasswordCommand)
        {            
            var result=await mediator.Send(changePasswordCommand);
            if(result)
            {
                return Ok(new { Message = "Password Updated Successfully" });
            }
            return NotFound(new { Message = "Credentials are Invalid" });
        }


        [HttpGet("VerifyEmail/{email}")]
        public async Task<IActionResult> verify(string email)
        {
            //VERIFYING THE EMAIL IS EXIST OR NOT 
            var res = await mediator.Send(new VerifyEmailQuery { Email = email });

            if (res)
            {
                return Ok(new { Message = "Email is verified" });
            }
            return BadRequest(new { message = "Email Does not Exist" });
        }

        //API FOR FORGOT THE PASSWORD
        [HttpPut("ForgotPassword")]
        public async Task<IActionResult> updatePassword(ForgotPasswordCommand forgotPassword)
        {
            //SENDING TO THE RESPECTIVE COMMAND HANDLER
            var result = await mediator.Send(forgotPassword);
            if (result)
            {
                return Ok(new { message = "Updated Successfully" });
            }
            return BadRequest(new { Message = "Record is not found" });
        }

        private string createJwt(int Id,string Username,string Role)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("this_is_another_very_long_secret_key_that_is_at_least_32_bytes_long");
            var identity = new ClaimsIdentity(new Claim[]
            {
            new Claim(ClaimTypes.Role, Role!),
            new Claim(ClaimTypes.Name,Username!),
            new Claim(ClaimTypes.NameIdentifier,Convert.ToString(Id))
            });
            var credentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = identity,
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = credentials
            };
            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            return jwtTokenHandler.WriteToken(token);
        }
    }
}
