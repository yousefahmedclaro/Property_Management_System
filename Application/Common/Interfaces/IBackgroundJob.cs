using System.Threading.Tasks;

namespace Claro.Application.Common.Interfaces
{
    public interface IBackgroundJob
    {
        public string CronRate();

        public Task Handle();
    }
}
