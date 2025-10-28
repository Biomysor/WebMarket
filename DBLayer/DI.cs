using DBLayer.Interfaces;
using DBLayer.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace DBLayer
{
    public static class DI
    {
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection service)
        {
            service.AddScoped<IUserRepository, UserRepository>();
            service.AddScoped<ICategoryRepository, CategoryRepository>();
            service.AddScoped<IProductRepository, ProductRepository>();
            service.AddScoped<ICartRepository, CartRepository>();
            service.AddScoped<IOrderRepository, OrderRepository>();
            service.AddScoped<IOrderDetailsRepository, OrderDetailsRepository>();
            service.AddScoped<IReviewRepository, ReviewRepository>();

            return service;
        }
    }
}
