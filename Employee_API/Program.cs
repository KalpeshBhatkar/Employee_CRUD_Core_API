using Employee_API.Model;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<EmployeeDbContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("TestConnection")));

builder.Services.AddCors();

builder.Services.AddCors(options =>
{
    //options.AddPolicy(name: "allowCors",
    //    builder =>
    //    {
    //        builder.WithOrigins("https://localhost:5197", "http://localhost:5197").AllowCredentials()
    //        .AllowAnyHeader().AllowAnyMethod();

    //    });

    options.AddPolicy("allowCors",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });

});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
app.UseCors("allowCors");
app.UseAuthorization();
app.MapControllers();

app.Run();
