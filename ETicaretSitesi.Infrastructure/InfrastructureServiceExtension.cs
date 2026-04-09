using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ETicaretSitesi.Application.Common.Interfaces;
using ETicaretSitesi.Infrastructure.Persistence;
using ETicaretSitesi.Infrastructure.Persistence.Repositories;

namespace ETicaretSitesi.Infrastructure
{
    /// <summary>
    /// Infrastructure DI Extension - Bağımlılıkları kaydet
    /// </summary>
    public static class InfrastructureServiceExtension
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            string connectionString)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Repositories (Generic olarak da kullanılabilir)
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            return services;
        }
    }
}
