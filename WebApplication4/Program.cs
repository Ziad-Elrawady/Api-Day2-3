
using Microsoft.AspNetCore.Builder;
using WebApplication4.Context;
using WebApplication4.Middelware;

namespace WebApplication4
{
    public class Program
    {
        public static void Main(string[] args)
        { 
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<StudentContext>();

            builder.Services.AddControllers();

            builder.Services.AddCors(p1 =>
            {
                p1.AddPolicy("Mypolice", option =>
                {
                    option.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                });

            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseMiddleware<ExceptionMiddleware>();
            app.UseMiddleware<LoggingMiddleware>();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI();
                app.UseSwagger();
            }


            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseCors("Mypolice");
            app.MapControllers();

            app.Run();
        }
    }
}
