using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Queries;
using System.Net;

namespace StargateAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AstronautDutyController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AstronautDutyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetAstronautDutiesByName(string name)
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

                var result = await _mediator.Send(new GetAstronautDutiesByNameRequest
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
        public async Task<IActionResult> CreateAstronautDuty([FromBody] CreateAstronautDuty request)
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