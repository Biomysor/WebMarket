using AutoMapper;
using BusinessLogic.Entities;
using BusinessLogic.Interfaces.Repository;
using BusinessLogic.Interfaces.Services;
using BusinessLogic.Repository;
using BusinessLogic.Services;
using DBLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogic
{
    public class MapperService : Profile
    {
        public MapperService()
        {
            CreateMap<DBLayer.Entities.Category, Category>().ReverseMap();
            CreateMap<DBLayer.Entities.Order, Order>().ReverseMap();
            CreateMap<DBLayer.Entities.OrderDetail, OrderDetail>().ReverseMap();
            CreateMap<DBLayer.Entities.Product, Product>().ReverseMap();
            CreateMap<DBLayer.Entities.Review, Review>().ReverseMap();
            CreateMap<DBLayer.Entities.ShoppingCart, ShoppingCart>().ReverseMap();
            CreateMap<DBLayer.Entities.User, User>().ReverseMap();
        }
    }
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDataAccessLayer();
            services.AddAutoMapper(cfg => cfg.AddProfile<MapperService>());


            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderDetailsRepository, OrderDetailsRepository>();
            services.AddScoped<IOrderDetailsService, OrderDetailsService>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IReviewService, ReviewService>();

            return services;
        }
    }
}
