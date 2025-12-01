using Employee_TravelBooking.Application.Features.Auth.Command.ChangePassword;
using Employee_TravelBooking.Application.Features.Auth.Command.Login;
using Employee_TravelBooking.Application.Features.Auth.Queries.VerifyEmail;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using EmployeeTravelBooking.Api.Controllers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IMediator> mockMediator;
        private readonly AuthController authController;
        public AuthControllerTests()
        {
            mockMediator = new Mock<IMediator>();
            authController=new AuthController(mockMediator.Object);
        }

        [Fact]
        public async Task LoginShouldReturnOK()
        {
            //ARRANGE

            var mock = new LoginCommand { Email = "mkmurali2019@gmail.com", Password = "Murali@7575" };
            mockMediator.Setup(x => x.Send(It.IsAny<LoginCommand>(), default)).ReturnsAsync(new EmployeeDto { Id=1,Email="mk@mk",FullName="Murali",DOB=new DateOnly(2001,1,1),Role="Manager",DepartmentId=1,Token= "mock-token", ManagerId=2});

            //ACT

            var result=await authController.login(mock);

            //ASSERT

            var okResult = Assert.IsType<OkObjectResult>(result);  // Verify the result is OkObjectResult (200)
            Assert.IsType<EmployeeDto>(okResult.Value);  // Verify the returned value is of type EmployeeDto

            var response = okResult.Value as EmployeeDto;
            Assert.NotNull(response); // Ensure the response is not null
            Assert.NotNull(response.Token); // Ensure the Token is set
        }

        [Fact]

        public async Task LoginShould_ReturnNotFoundRequest()
        {
            //ARRANGE

            var mock = new LoginCommand { Email = "mkmurali2019@gmail.com", Password = "Murali@7575" };
            mockMediator.Setup(x=>x.Send(It.IsAny<LoginCommand>(),default)).ReturnsAsync((EmployeeDto)null);

            //ACT

            var result=await authController.login(mock);

            //ASSERT

            var badResult=Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, badResult.StatusCode);
        }

        [Fact]
        public async Task Login_CommandIsNull_ReturnsBadRequest()
        {
            // Arrange
            LoginCommand command = null;

            // Act
            var result = await authController.login(command);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);
        }
        [Fact]
        public async Task ChangePassword_ValidCredentials_ReturnsOk()
        {
            // Arrange
            var changePasswordCommand = new ChangePasswordCommand { EmailId="mkmurali2019@gmail.com",OldPassword="Murali@7575", NewPassword = "Murali@7575" };
            mockMediator.Setup(m => m.Send(It.IsAny<ChangePasswordCommand>(), default)).ReturnsAsync(true);

            // Act
            var result = await authController.ChangePassword(changePasswordCommand);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200,okResult.StatusCode);
        }

        [Fact]
        public async Task ChangePassword_InvalidCredentials_ReturnsNotFound()
        {
            // Arrange
            var changePasswordCommand = new ChangePasswordCommand { EmailId = "mkmurali2019@gmail.com", OldPassword = "Murali@7575", NewPassword = "newPassword123" };
            mockMediator.Setup(m => m.Send(It.IsAny<ChangePasswordCommand>(), default)).ReturnsAsync(false);

            // Act
            var result = await authController.ChangePassword(changePasswordCommand);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task VerifyEmail_ValidEmail_ReturnsOk()
        {
            // Arrange
            string email = "test@example.com";
            mockMediator.Setup(m => m.Send(It.IsAny<VerifyEmailQuery>(), default)).ReturnsAsync(true);

            // Act
            var result = await authController.verify(email);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200,okResult.StatusCode);
        }

        [Fact]
        public async Task VerifyEmail_InvalidEmail_ReturnsBadRequest()
        {
            // Arrange
            string email = "nonexistent@example.com";
            mockMediator.Setup(m => m.Send(It.IsAny<VerifyEmailQuery>(), default)).ReturnsAsync(false);

            // Act
            var result = await authController.verify(email);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400,badRequestResult.StatusCode);
        }
    }
}
