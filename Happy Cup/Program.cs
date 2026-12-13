
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

using Repositories;
using Services;
using Happy_Cup.Hubs;
using Happy_Cup.Realtime;

namespace Happy_Cup
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--initialize-database").ToArray());

            // MVC
            builder.Services.AddScoped<OrderChangeBuffer>();
            builder.Services.AddScoped<OrderSaveInterceptor>();
            builder.Services.AddScoped<OrderTransactionInterceptor>();
            builder.Services.AddScoped<PublishOrderChangesFilter>();
            var mvc = builder.Services.AddControllersWithViews(options =>
                options.Filters.AddService<PublishOrderChangesFilter>());
            if (builder.Environment.IsDevelopment())
                mvc.AddRazorRuntimeCompilation();
            builder.Services.AddSignalR();
            builder.Services.AddDistributedMemoryCache();

            // Database
            builder.Services.AddDbContext<CoffeeGoDbContext>((services, options) =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString(
                        "DefaultConnectionString"))
                    .AddInterceptors(services.GetRequiredService<OrderSaveInterceptor>(),
                        services.GetRequiredService<OrderTransactionInterceptor>()));

            builder.Services.AddHttpContextAccessor();

            // Business Services
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<IVnPaymentService, VnPaymentService>();

            // Repository & Service
            builder.Services.AddScoped<IAdminRepository, AdminRepository>();
            builder.Services.AddScoped<IAdminService, AdminService>();

            builder.Services.AddScoped<IStaffRepository, StaffRepository>();
            builder.Services.AddScoped<IStaffService, StaffService>();
            builder.Services.AddScoped<IShipperRepository, ShipperRepository>();
            builder.Services.AddScoped<IShipperService, ShipperService>();
            // Authentication Cookie
            builder.Services
                .AddAuthentication(
                    CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.AccessDeniedPath = "/Auth/Login";
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;

                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy =
                        CookieSecurePolicy.SameAsRequest;
                });

            builder.Services.AddAuthorization();

            // Session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(60);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();
            if (args.Contains("--initialize-database"))
            {
                await Data.DatabaseInitializer.InitializeAsync(app.Services, app.Configuration);
                return;
            }

            // Error Handling
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Session
            app.UseSession();

            // Authentication & Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            // Attribute routes
            app.MapControllers();
            app.MapHub<OrderHub>("/hubs/orders", options => options.CloseOnAuthenticationExpiration = true);

            // Default Route
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
