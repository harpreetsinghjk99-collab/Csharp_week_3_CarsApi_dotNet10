using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using CarsApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CarsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CarsApiDb")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
