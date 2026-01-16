using EMS2026.Databases;
using EMS2026.Repository;
using Microsoft.EntityFrameworkCore;

namespace EMS2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ? Register DbContext
            builder.Services.AddDbContext<Database>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("default"))
            );

            // ? Register Repository
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            // ? Add Controllers
            builder.Services.AddControllers();

            // ? Add Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ? ADD CORS HERE
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:3000", "http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Swagger
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // ? USE CORS BEFORE Authorization
            app.UseCors("AllowFrontend");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
