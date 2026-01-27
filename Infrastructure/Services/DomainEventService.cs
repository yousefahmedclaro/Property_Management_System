using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Claro.Application.Common.Interfaces;
using Claro.Domain.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Claro.Infrastructure.Services
{
    public class DomainEventService : IDomainEventService
    {
        private readonly ILogger<DomainEventService> _logger;
        private readonly IServiceProvider            _serviceProvider;

        public DomainEventService(
            ILogger<DomainEventService> logger,
            IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public Task Publish(DomainEvent e, CancellationToken ct = default)
        {
            _logger.LogInformation("Publishing domain event. Event - {Event}", e.GetType().Name);

            return Handle(e, ct);
        }

        private Task Handle<T>(T e, CancellationToken ct)
        {
            var eventType = e.GetType();

            var handlerType  = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
            var handleMethod = handlerType.GetMethod(nameof(IDomainEventHandler<T>.Handle));

            if (handleMethod is null)
            {
                throw new InvalidOperationException("Could not find 'Handle' method implemented");
            }

            var handlers = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => handlerType.IsAssignableFrom(p) && p.IsClass)
                .ToList();

            if (!handlers.Any())
            {
                throw new InvalidOperationException(
                    $"Could not find an implementation for the interface {handlerType}");
            }

            if (handlers.Count > 1)
            {
                throw new InvalidOperationException(
                    $"Could not determine which implementation to use for the interface {handlerType}");
            }

            var instance = ActivatorUtilities.CreateInstance(_serviceProvider, handlers.First());

            return (Task) handleMethod.Invoke(instance, new object[] { e, ct });
        }
    }
}
