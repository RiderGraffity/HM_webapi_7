using HM_webapi_7.Model; 
using Microsoft.AspNetCore.Mvc; 
using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.EntityFrameworkCore;

namespace HM_webapi_7
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<ProductsDbContext>(options =>
    options.UseNpgsql(
        "Host=localhost;Port=5432;Database=Shop;Username=postgres;Password=1111"
    ));
            builder.Services.AddScoped<IDbServis, DbServis>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
