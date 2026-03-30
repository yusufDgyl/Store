using Entities.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Contracts;
using Services;
using Services.Contracts;
using Store.Infrastructure.Mapper;
using Store.Models;

namespace Store.Infrastructure.Extensions
{
    public static class ServiceExtension
    {
        public static void ConfigureDbContext(this IServiceCollection service, IConfiguration configuration)
        {
            service.AddDbContext<RepositoryContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("mssqlconnection"),
                    b => b.MigrationsAssembly("Store"));

                options.EnableSensitiveDataLogging(true);
            });
        }
        public static void ConfigureIdentity(this IServiceCollection service)
        {
            service.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedEmail = false;
                options.User.RequireUniqueEmail = true;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 2;
            }).AddEntityFrameworkStores<RepositoryContext>();
        }
        public static void ConfigureSession(this IServiceCollection service)
        {
            service.AddDistributedMemoryCache();
            service.AddSession(opt =>
            {
                opt.Cookie.Name = "StoreApp.Session";
                opt.IdleTimeout = TimeSpan.FromMinutes(10);
            });

            service.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            service.AddHttpContextAccessor();

            service.AddScoped<Cart>(c => CartSession.GetCart(c));


        }
        public static void ConfigureRepositoryRegistration(this IServiceCollection service)
        {
            service.AddScoped<IProductRepository, ProductRepository>();
            service.AddScoped<IRepositoryManager, RepositoryManager>();
            service.AddScoped<ICategoryRepository, CategoryRepository>();
            service.AddScoped<IOrderRepository, OrderRepository>();
        }
        public static void ConfigureServiceRegistration(this IServiceCollection service)
        {
            service.AddScoped<IServiceManager, ServiceManager>();
            service.AddScoped<IProductService, ProductService>();
            service.AddScoped<ICategoryService, CategoryService>();
            service.AddScoped<IOrderService, OrderService>();
            service.AddScoped<IAuthService, AuthManager>();
       }
        public static void ConfigureAutoMapper(this IServiceCollection service)
        {
            service.AddAutoMapper(opt =>
            {
                opt.AddProfile(new MappingProfile());
            });
        }
        public static void ConfigureRouting(this IServiceCollection service)
        {
            service.AddRouting(opt =>
            {
                opt.LowercaseUrls = true;
                opt.AppendTrailingSlash = false;
            });
        }
        public static void ConfigureApplicationCookie(this IServiceCollection service)
        {
            service.ConfigureApplicationCookie(opt =>
            {
                opt.LoginPath = new PathString("/Account/Login");
                opt.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
                opt.ExpireTimeSpan = TimeSpan.FromMinutes(10);
                opt.AccessDeniedPath = new PathString("/Account/AccessDenied");
            });
        }
    }
}
