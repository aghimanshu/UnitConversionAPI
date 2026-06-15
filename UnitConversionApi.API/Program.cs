using FluentValidation;
using FluentValidation.AspNetCore;
using Serilog;
using UnitConversionApi.API.DTOs;
using UnitConversionApi.API.Middleware;
using UnitConversionApi.API.Services;
using UnitConversionApi.API.Services.Interfaces;
using UnitConversionApi.API.Validators;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services
    .AddScoped<IConversionService,
               ConversionService>();

builder.Services
    .AddFluentValidationAutoValidation();

builder.Services
    .AddScoped<IValidator<ConversionRequest>,
               ConversionRequestValidator>();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();