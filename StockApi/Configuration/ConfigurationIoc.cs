using StockApi.Application.Interfaces;
using StockApi.Application.Services;
using StockApi.Domain.Interfaces;
using StockApi.Infrastructure.Repositories;

namespace StockApi.Configuration
{
    public static class ConfigurationIoc
    {
        public static void IocAddTransientRepository(IServiceCollection services)
        {
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IVehicleRepository, VehicleRepository>();
        }

        public static void IocAddTransientService(IServiceCollection services)
        {
            services.AddTransient<IProductService, ProductService>();
            services.AddTransient<IVehicleService, VehicleService>();
        }
    }
}
