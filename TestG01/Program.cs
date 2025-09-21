using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TestG01.Controllers;

namespace TestG01
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var WepApplicationBuilder = WebApplication.CreateBuilder();


            WepApplicationBuilder.Services.AddControllersWithViews();
            var app=WepApplicationBuilder.Build();
            if(app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            #region UseRouting
            // app.UseRouting();
            //app.UseEndpoints(Endpoints =>
            //{
            //   Endpoints.MapGet("/", async context =>
            //    {
            //        await context.Response.WriteAsync("Hello World!");
            //    });
            //}); 
            #endregion

            app.MapControllerRoute(name: "Default", "{Controller=Home}/{Action=Index}/{id:int?}");
                app.Run();
        }

       
    }
          
}
