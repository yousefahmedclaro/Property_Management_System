using Claro.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Api
{
    [ApiController]
    [Route("api/v{v:apiVersion}/[area]/[controller]")]
    public abstract class ApiBase : ControllerBase
    {
        private IMediator _mediator;

        protected IMediator Mediator
            => _mediator ??= HttpContext.RequestServices.GetService<IMediator>()
                             ?? throw new ArgumentNullException(nameof(Mediator), "Mediator service not registered");

        protected async Task<ActionResult<T>> Execute<T>(IRequest<T> request, CancellationToken token) where T : class => request is not null
            ? Ok(await Mediator.Send(request, token))
            : StatusCode(StatusCodes.Status405MethodNotAllowed);

        protected async Task<ActionResult<HttpResult<T>>> Execute<T>(IRequest<T> request) where T : IConvertible => request is not null
            ? Ok(HttpResult<T>.Create(await Mediator.Send(request)))
            : StatusCode(StatusCodes.Status405MethodNotAllowed);

        protected async Task<ActionResult> Execute(IRequest request)
        {
            if (request is null)
            {
                return StatusCode(StatusCodes.Status405MethodNotAllowed);
            }

            await Mediator.Send(request);

            return NoContent();
        }

        protected async Task<ActionResult> Execute(ILongRunningRequest request)
        {
            if (request is null)
            {
                return StatusCode(StatusCodes.Status405MethodNotAllowed);
            }

            await Mediator.Send(request);

            return Accepted();
        }

        protected async Task<ActionResult<T>> Execute<T>(ILongRunningRequest<T> request, CancellationToken token)
            where T : class
            => request is not null
                ? Accepted(await Mediator.Send(request, token))
                : StatusCode(StatusCodes.Status405MethodNotAllowed);

        protected async Task<ActionResult<HttpResult<T>>> Execute<T>(ILongRunningRequest<T> request)
            where T : IConvertible
            => request is not null
                ? Accepted(HttpResult<T>.Create(await Mediator.Send(request)))
                : StatusCode(StatusCodes.Status405MethodNotAllowed);
    }
}
