using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SendMailApi.Models;
using SendMailApi.Services;
using SendMailApi.Services.Interfaces;

namespace SendMailApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Adatbázis bekötése (MySQL)
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!));

            // 2. Email küldő szerviz bekötése (fontos, hogy a Build() ELŐTT legyen!)
            builder.Services.AddScoped<ISend, Send>();

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
