using DomainLayer.Contract;
using InfrastructureLayer.Database;
using InfrastructureLayer.Repository;
using Microsoft.Extensions.DependencyInjection;
using ServicesLayer.Abstraction;
using ServicesLayer.Service;

namespace InfrastructureLayer.Common
{
    public static class AddRepositoryRegiste
    {
        public static IServiceCollection  AddRepository(this IServiceCollection services)
        {
            services.AddScoped<IDataSeed, DataSeed>()
           .AddScoped<IOrderRepository, OrderRepository>()
           .AddScoped<IEmailConfirm, EmailConfirm>()
           .AddScoped<IBasketReoository, BasketReoository>();

            services.AddHttpClient<ISupabaseStorageService, SupabaseStorageService>();


            services.AddScoped<IUnitOfWork, UnitOfWork>();

       
            return services;
        }
    }
}
