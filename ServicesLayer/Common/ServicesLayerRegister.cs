using Microsoft.Extensions.DependencyInjection;
using ServicesLayer.Abstraction;
using ServicesLayer.Mapper;
using ServicesLayer.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Common
{
    public static class ServicesLayerRegister
    {
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>()
            .AddScoped<ICategoryService, CategoryService>()
            .AddScoped<IBeanService, BeanService>()
            .AddScoped<IOrderService, OrderService>()
            .AddScoped<IBasketService, BasketService>()
            .AddScoped<IAuthenticationService, AuthenticationService>()
            .AddScoped<IDeliveryService, DeliveryService>()
            .AddScoped<IDrinkService, DrinkService>();

            services.AddScoped<IServiceManager, ServiceManager>();
            services.AddScoped<Func<IProductService>>(option => () => option.GetRequiredService<IProductService>())
                    .AddScoped<Func<IOrderService>>(option => () => option.GetRequiredService<IOrderService>())
                    .AddScoped<Func<ICategoryService>>(option => () => option.GetRequiredService<ICategoryService>())
                    .AddScoped<Func<IBeanService>>(option => () => option.GetRequiredService<IBeanService>())
                    .AddScoped<Func<IBasketService>>(option => () => option.GetRequiredService<IBasketService>())
                    .AddScoped<Func<IDrinkService>>(option => () => option.GetRequiredService<IDrinkService>())
                    .AddScoped<Func<IAuthenticationService>>(option => () => option.GetRequiredService<IAuthenticationService>())
                    .AddScoped<Func<IDeliveryService>>(option => () => option.GetRequiredService<IDeliveryService>());



            services.AddAutoMapper(_ => { }, typeof(DrinkMapper).Assembly);

            return services;
        }
    }
}
