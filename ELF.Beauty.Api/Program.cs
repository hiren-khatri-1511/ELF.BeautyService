using ELF.Beauty.Api.Helpers;
using ELF.Beauty.Api.Middleware;
using ELF.Beauty.Application.Services;
using ELF.Beauty.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<AuthenticationFilter>();
builder.Services.AddSwaggerWithSecurityDefinition(AppConstants.SwaggerApiTitle, $"v{AppConstants.ApiMajorVersion}");

builder.Services.AddApiVersioning(o =>
{
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.DefaultApiVersion = new ApiVersion(AppConstants.ApiMajorVersion, AppConstants.ApiMinorVersion);
    o.ReportApiVersions = true;
});

builder.Services.AddScoped<IBreweryService, BreweryService>();
builder.Services.AddHttpClient<IBreweryClient, BreweryClient>(client =>
{
    var baseUrl = Environment.GetEnvironmentVariable(AppConstants.OpenBreweryBaseUrl) ?? string.Empty;
    client.BaseAddress = new Uri(baseUrl);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler());

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
