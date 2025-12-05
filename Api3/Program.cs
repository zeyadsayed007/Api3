using AutoMapper;
using ECommerce.API.Extensions;
using ECommerce.Application.Services;
using ECommerce.Infrastructure.Data;
using ECommerce.Shared.Dtos;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register AutoMapper profile from shared project
builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);

// Register ProductService manually since in extensions I used AddScoped<IProductService, ProductService>()
// But ensure dependent repositories resolved:
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

// Seed sample data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<StoreContext>();
    await StoreContextSeed.SeedAsync(context);
}

app.Run();
