using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contract
{
    public interface IBasketReoository
    {
        Task<Basket?> GetBasketByUserId(string userId);
        Task SetBasket(Basket basket , string userId);
        Task DeleteBasket(string userId);
    }
}
