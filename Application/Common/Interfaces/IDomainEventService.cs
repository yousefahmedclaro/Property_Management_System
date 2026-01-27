using System.Threading;
using System.Threading.Tasks;
using Claro.Domain.Models;

namespace Claro.Application.Common.Interfaces
{
    public interface IDomainEventService
    {
        Task Publish(DomainEvent e, CancellationToken ct = default);
    }
}
