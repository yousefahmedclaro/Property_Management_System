using System.Threading;
using System.Threading.Tasks;
using Claro.Domain.Models;

namespace Claro.Application
{
    public interface IClaroDbContext
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);

        void TriggerDomainEventHandlers(params DomainEvent[] domainEvents);

        Task BeginTransactionAsync();

        Task CommitTransactionAsync();

        void RollbackTransaction();

        void VRemove(AuditableEntity entity);
    }
}
