using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using ShopDemo.Application.Interfaces;
using ShopDemo.Application.Services;
using ShopDemo.Infrastructure.Data;
using ShopDemo.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IProductRepositorie, ProductRepositorie>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/hello", () => "Hello World!")
    .Produces(200,typeof(string));

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
