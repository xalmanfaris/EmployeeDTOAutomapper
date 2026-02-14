using Microsoft.EntityFrameworkCore;
using sqldatabase.Data;
using sqldatabase.Mapping;
using sqldatabase.Models;
using sqldatabase.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddMvc();
// ✅ Add DbContext with Lazy Loading
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
    .UseLazyLoadingProxies());

// ✅ Add AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// ✅ Register Service Layer
builder.Services.AddScoped<IEmployee, EmployeeService>();

// ✅ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
 