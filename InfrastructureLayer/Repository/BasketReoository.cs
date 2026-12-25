using DomainLayer.Contract;
using DomainLayer.Entity;
using StackExchange.Redis;
using System.Text.Json;

namespace InfrastructureLayer.Repository
{
    internal class BasketReoository : IBasketReoository
    {
        private readonly IDatabase database;

        public BasketReoository(IConnectionMultiplexer connection)
        {
            database = connection.GetDatabase();
        }

        public async Task<Basket?> GetBasketByUserId(string userId)
        {
            var basket = await database.StringGetAsync(userId);
             
            if (basket.IsNullOrEmpty)
                return null;

            return JsonSerializer.Deserialize<Basket>(basket!);
        }

        public async Task SetBasket(Basket basket, string userId)
        {
            var result=JsonSerializer.Serialize(basket);
            await database.StringSetAsync(userId, result,TimeSpan.FromDays(7));
        }
        public async Task DeleteBasket(string userId)
        {
            await database.KeyDeleteAsync(userId);
        }
    }
}
