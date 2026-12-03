using Microsoft.AspNetCore.Mvc;
using MVC01.CustomMiddleWare;
using MVC01.Models;
using System.Diagnostics;

namespace MVC01.Controllers;
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

           app.Use(async (context, next) =>
            {
                Console.WriteLine("Hello");
                await next(context);
                Console.WriteLine("Bye");

            });

            app.UseMiddleware<RequestTimingMiddleWare>();
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
               
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

        app.MapControllerRoute(
            name: "shop",
            pattern: "shop/{id:int}",
            defaults: new 
            { 
                controller = "Products", 
                action = "GetByCode"
            }
            );

            app.MapControllerRoute(           //convention routing
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();



            app.Run();
        }
    }
