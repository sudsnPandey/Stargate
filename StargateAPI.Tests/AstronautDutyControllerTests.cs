using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using StargateAPI.Controllers;

namespace StargateAPI.Tests
{
    public class AstronautDutyControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly AstronautDutyController _controller;

        public AstronautDutyControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new AstronautDutyController(_mediatorMock.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext()
                }
            };
        }

        [Fact]
        public async Task GetAstronautDutiesByName_EmptyName_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.GetAstronautDutiesByName("");

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(400, objectResult.StatusCode);
        }

        [Fact]
        public async Task GetAstronautDutiesByName_ValidName_ReturnsOk()
        {
            // Arrange
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAstronautDutiesByNameRequest>(), default))
                .ReturnsAsync(new GetAstronautDutiesByNameResult());
            // Act
            var result = await _controller.GetAstronautDutiesByName("Alice");
            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
        }

        [Fact]
        public async Task GetAstronautDutiesByName_HandlesBadHttpRequestException()
        {
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAstronautDutiesByNameRequest>(), default))
                .ThrowsAsync(new BadHttpRequestException("not found"));

            var result = await _controller.GetAstronautDutiesByName("Nobody");

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(400, objectResult.StatusCode);
        }

        [Fact]
        public async Task GetAstronautDutiesByName_HandlesGenericException()
        {
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAstronautDutiesByNameRequest>(), default))
                .ThrowsAsync(new Exception("unexpected"));

            var result = await _controller.GetAstronautDutiesByName("Alice");

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
        }

        [Fact]
        public async Task CreateAstronautDuty_InvalidModel_ReturnsBadRequest()
        {
            _controller.ModelState.AddModelError("Name", "Required");

            var result = await _controller.CreateAstronautDuty(new CreateAstronautDuty
            {
                Name = "",
                Rank = "1LT",
                DutyTitle = "Cmdr",
                DutyStartDate = DateTime.Now
            });

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(400, objectResult.StatusCode);
        }

        [Fact]
        public async Task CreateAstronautDuty_ValidRequest_ReturnsOk()
        {
            _mediatorMock.Setup(m => m.Send(It.IsAny<CreateAstronautDuty>(), default))
                .ReturnsAsync(new CreateAstronautDutyResult { Id = 1 });

            var result = await _controller.CreateAstronautDuty(new CreateAstronautDuty
            {
                Name = "Alice",
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = DateTime.Now
            });

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
        }

        [Fact]
        public async Task CreateAstronautDuty_HandlesBadHttpRequestException()
        {
            _mediatorMock.Setup(m => m.Send(It.IsAny<CreateAstronautDuty>(), default))
                .ThrowsAsync(new BadHttpRequestException("person not found"));

            var result = await _controller.CreateAstronautDuty(new CreateAstronautDuty
            {
                Name = "Nobody",
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = DateTime.Now
            });

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(400, objectResult.StatusCode);
        }

        [Fact]
        public async Task CreateAstronautDuty_HandlesGenericException()
        {
            _mediatorMock.Setup(m => m.Send(It.IsAny<CreateAstronautDuty>(), default))
                .ThrowsAsync(new Exception("unexpected"));

            var result = await _controller.CreateAstronautDuty(new CreateAstronautDuty
            {
                Name = "Alice",
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = DateTime.Now
            });

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
        }
    }
}
