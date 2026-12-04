using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderManagementApp.Data;
using OrderManagementApp.Repositories;
using OrderManagementApp.Services;
using Serilog;

namespace OrderManagementApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connString = builder.Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
            }
            builder.Services.AddDbContext<OrderManagementAppDbContext>(options => options.UseSqlServer(connString));

            builder.Services.AddRepositories();

            builder.Host.UseSerilog((context, config) =>
            {
                config.ReadFrom.Configuration(context.Configuration);
            });
            builder.Services.AddAutoMapper(cfg => {
            }, AppDomain.CurrentDomain.GetAssemblies()); 
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IStaffService, StaffService>();
            builder.Services.AddScoped<IOrderItemService, OrderItemService>();
            builder.Services.AddScoped<IApplicationService, ApplicationService>();
            builder.Services.AddScoped<IInventoryService, InventoryService>();
            builder.Services.AddLogging();

            builder.Services.AddScoped<IApplicationService, ApplicationService>();
           
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(option =>
            {
                option.LoginPath = "/User/Login";
                option.ExpireTimeSpan = TimeSpan.FromMinutes(30);
            });
            var app = builder.Build();

            // Seed initial data (admin, user,sample products) in Development
            if (app.Environment.IsDevelopment())
            {
                DbSeeder.SeedAsync(app.Services).GetAwaiter().GetResult();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=User}/{action=Login}/{id?}");
            app.Run();
        }
    }
}
