using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Security;
using System.Threading.Tasks;
using Claro.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Claro.Infrastructure.Services.SmsServices
{
    public class SmsEgService : ISmsService
    {
        private readonly IConfiguration   _configuration;
        private readonly IHostEnvironment _env;
        private readonly SmsEgSettings    _smsEgSettings;

        public SmsEgService(IConfiguration configuration, IOptions<SmsEgSettings> smsSettings, IHostEnvironment env)
        {
            _configuration = configuration;
            _smsEgSettings = smsSettings.Value;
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
                await SendBySmsEg(phoneNumber, message);
            }
            catch (Exception ex)
            {
                //TODO:
                Console.WriteLine(ex);
            }
        }

        private async Task SendBySmsEg(string phoneNumber, string message)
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
                BaseAddress = new Uri(_smsEgSettings.Uri)
            };

            phoneNumber = phoneNumber.Remove(0, 1);

            var response = await httpClient.PostAsJsonAsync(
                "sms/api/json",
                new
                {
                    username   = _smsEgSettings.UserName,
                    password   = _smsEgSettings.Password,
                    sendername = _smsEgSettings.SenderID,
                    mobiles    = phoneNumber,
                    message
                });

            await response.Content.ReadAsStringAsync();
        }
    }


    public class SmsEgSettings
    {
        public string Uri { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SenderID { get; set; }
    }
}
