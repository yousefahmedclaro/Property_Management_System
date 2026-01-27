using System;
using Claro.Application.Common.Interfaces;

namespace Claro.Infrastructure.Services
{
    public class DateTimeService : IDateTime
    {
        public DateTime Now => DateTime.UtcNow;
    }
}
