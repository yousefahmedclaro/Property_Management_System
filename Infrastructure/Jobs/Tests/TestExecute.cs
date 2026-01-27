using System;
using System.Threading.Tasks;
using Claro.Application.Common.Interfaces;
using Hangfire;

namespace Claro.Infrastructure.Jobs.Tests
{
    public class TestExecute : IBackgroundJob
    {
        public string CronRate() => Cron.Never();


        public Task Handle() => Task.FromResult(() => Console.WriteLine("ldasf"));
    }
}
