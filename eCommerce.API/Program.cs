using System.Text.Json.Serialization;
using eCommerce.API.Middlewares;
using eCommerce.Core;
using eCommerce.Infrastructure;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Logging.Console;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Custom Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCore(builder.Configuration);

// Add controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
 builder.Services.AddEndpointsApiExplorer();

// Logging Configuration
 builder.Logging.ClearProviders();
 builder.Logging.AddConsole(options =>
 {
     options.FormatterName = ConsoleFormatterNames.Simple;
 });

 builder.Services.Configure<SimpleConsoleFormatterOptions>(options =>
 {
     options.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
     options.IncludeScopes = false;
 });

// FluentValidations
 builder.Services.AddFluentValidationAutoValidation();

// Build the application.
var app = builder.Build();

// Add 
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Routing
app.UseRouting();

//Auth
app.UseAuthentication();
app.UseAuthorization();

// Controller routes
app.MapControllers();
app.Run();