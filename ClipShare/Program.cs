using System;
using System.Threading.Tasks;
using ClipShare.Core.Entities;
using ClipShare.DataAccess.Data;
using ClipShare.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClipShare;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
        builder.AddApplicationServices();
        builder.AddAuthenticationServices();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseSession();

        app.MapStaticAssets();
        app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

        await InitializeContextAsync();
        await app.RunAsync();

        async Task InitializeContextAsync()
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;

            try
            {
                var context = scope.ServiceProvider.GetRequiredService<Context>();

                var userManager = scope.ServiceProvider.GetService<UserManager<AppUser>>();
                var roleManager = scope.ServiceProvider.GetService<RoleManager<AppRole>>();
                await ContextInitializer.InitializeAsync(context, userManager, roleManager);
            }
            catch (Exception e)
            {
                var logger = services.GetService<ILogger<Program>>();
                logger.LogError(e, "An error occurred creating the DB.");
            }
        }
    }
}