using System.Collections.Generic;
using System.Threading.Tasks;
using Claro.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Claro.Infrastructure.Middleware
{
    public class DomainEventMiddleware(RequestDelegate next)
    {
        public const string DomainEventsKey = "DomainEventsKey";

        public async Task InvokeAsync(HttpContext context, IPublisher publisher)
        {
            context.Response.OnCompleted(() =>
            {
                try
                {
                    if (context.Items.TryGetValue(DomainEventsKey, out var value) &&
                        value is List<DomainEvent> domainEvents)
                    {
                        async void PublishEvent(DomainEvent nextEvent)
                        {
                            await publisher.Publish(nextEvent);
                        }

                        domainEvents.ForEach(PublishEvent);
                    }
                }
                catch
                {
                    // Handle eventual consistency exceptions
                }

                return Task.CompletedTask;
            });

            await next(context);
        }
    }
}
