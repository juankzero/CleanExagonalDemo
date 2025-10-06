using Application.Services;
using Adapters.Outbound.InMemory;
using Domain.Ports;

var builder = WebApplication.CreateBuilder(args);

// Hex wiring: Application depends on Domain; Inbound depends on Application; Outbound implements Domain ports
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register ports and services
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();

app.Run();

// Visible for WebApplicationFactory in tests
public partial class Program { }
