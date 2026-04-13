using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using System.Net;

namespace StargateAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PersonController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetPeople()
        {
            try
            {
                var result = await _mediator.Send(new GetPeople());

                return this.GetResponse(result);
            }
            catch (BadHttpRequestException ex)
            {
                return this.GetResponse(new BaseResponse
                {
                    Message = ex.Message,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.BadRequest
                });
            }
            catch (Exception)
            {
                return this.GetResponse(new BaseResponse
                {
                    Message = "An unexpected error occurred",
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetPersonByName(string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return this.GetResponse(new BaseResponse
                    {
                        Message = "Name is required",
                        Success = false,
                        ResponseCode = (int)HttpStatusCode.BadRequest
                    });

                var result = await _mediator.Send(new GetPersonByName
                {
                    Name = name
                });

                return this.GetResponse(result);
            }
            catch (BadHttpRequestException ex)
            {
                return this.GetResponse(new BaseResponse
                {
                    Message = ex.Message,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.BadRequest
                });
            }
            catch (Exception)
            {
                return this.GetResponse(new BaseResponse
                {
                    Message = "An unexpected error occurred",
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }

        [HttpPost("")]
        public async Task<IActionResult> CreatePerson([FromBody] CreatePerson request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return this.GetResponse(new BaseResponse
                    {
                        Message = "Invalid request",
                        Success = false,
                        ResponseCode = (int)HttpStatusCode.BadRequest
                    });

                var result = await _mediator.Send(request);

                return this.GetResponse(result);
            }
            catch (BadHttpRequestException ex)
            {
                return this.GetResponse(new BaseResponse
                {
                    Message = ex.Message,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.BadRequest
                });
            }
            catch (Exception)
            {
                return this.GetResponse(new BaseResponse
                {
                    Message = "An unexpected error occurred",
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }
    }
}