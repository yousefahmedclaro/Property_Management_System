using System.Threading.Tasks;

namespace Claro.Application.Common.Interfaces
{
    public interface ISmsService
    {
        Task SendMessage(string phoneNumber, string message);
    }
}
