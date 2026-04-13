using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using System.Text.Json;

namespace StargateAPI.Business.Commands
{
    public class RequestLogBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly StargateContext _context;

        public RequestLogBehavior(StargateContext context)
        {
            _context = context;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestType = typeof(TRequest).Name;
            var requestData = JsonSerializer.Serialize(request);
            var timestamp = DateTime.UtcNow;

            try
            {
                var response = await next();

                var log = new RequestLog
                {
                    RequestType = requestType,
                    RequestData = requestData,
                    Timestamp = timestamp,
                    Success = true
                };

                _context.RequestLogs.Add(log);
                await _context.SaveChangesAsync(cancellationToken);

                return response;
            }
            catch (Exception ex)
            {
                var log = new RequestLog
                {
                    RequestType = requestType,
                    RequestData = requestData,
                    Timestamp = timestamp,
                    Success = false,
                    ErrorMessage = ex.Message
                };

                _context.RequestLogs.Add(log);
                await _context.SaveChangesAsync(cancellationToken);

                throw;
            }
        }
    }
}