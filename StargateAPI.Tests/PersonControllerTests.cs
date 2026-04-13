using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using StargateAPI.Controllers;

namespace StargateAPI.Tests;

public class PersonControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly PersonController _controller;

    public PersonControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new PersonController(_mediatorMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    [Fact]
    public async Task GetPeople_ReturnsOk()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPeople>(), default))
            .ReturnsAsync(new GetPeopleResult());

        var result = await _controller.GetPeople();

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(200, objectResult.StatusCode);
    }

    [Fact]
    public async Task GetPeople_HandlesBadHttpRequestException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPeople>(), default))
            .ThrowsAsync(new BadHttpRequestException("test error"));

        var result = await _controller.GetPeople();

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task GetPeople_HandlesGenericException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPeople>(), default))
            .ThrowsAsync(new Exception("unexpected"));

        var result = await _controller.GetPeople();

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, objectResult.StatusCode);
    }

    [Fact]
    public async Task GetPersonByName_EmptyName_ReturnsBadRequest()
    {
        var result = await _controller.GetPersonByName("");

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task GetPersonByName_ValidName_ReturnsOk()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPersonByName>(), default))
            .ReturnsAsync(new GetPersonByNameResult());

        var result = await _controller.GetPersonByName("Alice");

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(200, objectResult.StatusCode);
    }

    [Fact]
    public async Task GetPersonByName_HandlesBadHttpRequestException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPersonByName>(), default))
            .ThrowsAsync(new BadHttpRequestException("not found"));

        var result = await _controller.GetPersonByName("Nobody");

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task CreatePerson_InvalidModel_ReturnsBadRequest()
    {
        _controller.ModelState.AddModelError("Name", "Required");

        var result = await _controller.CreatePerson(new CreatePerson { Name = "" });

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task CreatePerson_ValidRequest_ReturnsOk()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePerson>(), default))
            .ReturnsAsync(new CreatePersonResult { Id = 1 });

        var result = await _controller.CreatePerson(new CreatePerson { Name = "Alice" });

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(200, objectResult.StatusCode);
    }

    [Fact]
    public async Task CreatePerson_HandlesBadHttpRequestException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePerson>(), default))
            .ThrowsAsync(new BadHttpRequestException("duplicate"));

        var result = await _controller.CreatePerson(new CreatePerson { Name = "Alice" });

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task CreatePerson_HandlesGenericException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePerson>(), default))
            .ThrowsAsync(new Exception("unexpected"));

        var result = await _controller.CreatePerson(new CreatePerson { Name = "Alice" });

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, objectResult.StatusCode);
    }
}

