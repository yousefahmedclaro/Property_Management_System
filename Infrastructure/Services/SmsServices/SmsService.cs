using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Security;
using System.Threading.Tasks;
using Claro.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;

namespace Claro.Infrastructure.Services.SmsServices
{
    public class SmsService : ISmsService
    {
        private readonly IConfiguration   _configuration;
        private readonly IHostEnvironment _env;

        public SmsService(IConfiguration configuration, IHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        public async Task SendMessage(string phoneNumber, string message)
        {
            if (phoneNumber is null || message is null)
            {
                return;
            }

            try
            {
                //await SendByAmazon(number, message);
                await SendByCequens(phoneNumber, message);
            }
            catch
            {
                // ignored
            }
        }

        private async Task SendByCequens(string phoneNumber, string message)
        {
            var clientHandler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, sslPolicyErrors) =>
                {
                    if (_env.IsDevelopment())
                    {
                        return true;
                    }

                    return sslPolicyErrors == SslPolicyErrors.None;
                }
            };

            var httpClient = new HttpClient(clientHandler)
            {
                BaseAddress = new Uri(_configuration["Cequens:Uri"])
            };

            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _configuration["Cequens:Token"]);

            var response2 = await httpClient.PostAsJsonAsync(
                "sms/v1/messages",
                new
                {
                    senderName      = _configuration["Cequens:SenderName"],
                    messageType     = "text",
                    acknowledgement = 0,
                    flashing        = 0,
                    messageText     = message,
                    recipients      = phoneNumber
                });

            await response2.Content.ReadAsStringAsync();
        }
    }

    public class CequensAuthResponse
    {
        public DataResponse Data { get; set; }

        public class DataResponse
        {
            [JsonProperty("access_token")] public string AccessToken { get; set; }
        }
    }
}
