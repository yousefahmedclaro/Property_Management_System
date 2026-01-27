using API;
using API.Configurations;

var builder = WebApplication.CreateBuilder(args);

builder.Host.ConfigureLogging();

builder.Services.ConfigureServices(builder.Configuration, builder.Environment);

var app = builder.Build();

app.ConfigureTheApp(builder.Configuration, builder.Environment);


app.Run();
