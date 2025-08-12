using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UrbanInsights.API.Data;
using UrbanInsights.API.DTOs;
using UrbanInsights.API.Interfaces;
using UrbanInsights.API.Middleware;
using UrbanInsights.API.Repositories;
using UrbanInsights.API.Services;
using UrbanInsights.API.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICityRepository, CityRepository>();

builder.Services.AddMemoryCache();

builder.Services.AddScoped<ICityService, CityService>();

builder.Services.AddScoped<IWeatherService, MockWeatherService>();

builder.Services.AddHttpClient<IExternalApiService, ExternalApiService>();

builder.Services.AddScoped<IValidator<CreateCityDto>, CreateCityDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateCityDto>, UpdateCityDtoValidator>();

builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();