using System.Threading;
using System.Threading.Tasks;
using Claro.Application.Common.Interfaces;
using MediatR;

namespace Claro.Infrastructure.Services
{
    public class Sender(IMediator mediator) : IClaroSender
    {
        public Task<TResponse> Send<TResponse>(
            IRequest<TResponse> request,
            CancellationToken cancellationToken = default)
            => mediator.Send(request, cancellationToken);
    }
}
