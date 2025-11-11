using System.Text.Json;
using E_CommerceWebAPPC44G01.CustomMiddleWares;
using E_CommerceWebAPPC44G01.Extensions;
using Persistance;
using Persistance.Repositories;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace E_CommerceWebAPPC44G01
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            builder.Services.AddSwagerServices();
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddWebApplicationServices(builder.Configuration);
            builder.Services.AddJwtService(builder.Configuration);

            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyHeader();
                    builder.AllowAnyMethod();
                    builder.AllowAnyOrigin();
                });
            });
            builder.Services.AddTransient<PictureUrlResolver>();

            var app = builder.Build();
            await app.SeedDataBaseAsync();
            app.UseMiddleware<CustomExceptionHandlerMiddleWare>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.ConfigObject = new ConfigObject()
                    {
                        DisplayRequestDuration = true
                    };
                    options.DocumentTitle = "ECommerceAPI";
                    options.JsonSerializerOptions = new System.Text.Json.JsonSerializerOptions()
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };
                    options.DocExpansion(DocExpansion.None);
                    options.EnableFilter();
                    options.EnablePersistAuthorization();
                });
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseCors("AllowAll");
            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}
