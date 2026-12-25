using ServicesLayer.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service
{
    internal class ServiceManager : IServiceManager
    {
        private readonly Func<IProductService> product;
        private readonly Func<IAuthenticationService> auth;
        private readonly Func<IBasketService> basket;
        private readonly Func<IBeanService> bean;
        private readonly Func<ICategoryService> category;
        private readonly Func<IDeliveryService> delivery;
        private readonly Func<IDrinkService> drink;
        private readonly Func<IOrderService> order;

        public ServiceManager(Func<IProductService> product,
            Func<IAuthenticationService> auth ,
            Func<IBasketService> basket ,
            Func<IBeanService> bean ,
            Func<ICategoryService> category,
            Func<IDeliveryService> delivery,
            Func<IDrinkService> drink,
            Func<IOrderService> order)
        {
            this.product = product;
            this.auth = auth;
            this.basket = basket;
            this.bean = bean;
            this.category = category;
            this.delivery = delivery;
            this.drink = drink;
            this.order = order;
        }


        public IAuthenticationService authenticationService()=>auth.Invoke();

        public IBasketService basketService()=>basket.Invoke();

        public IBeanService beanService()=>bean.Invoke();

        public ICategoryService categoryService()=>category.Invoke();

        public IDeliveryService deliveryService()=>delivery.Invoke();

        public IDrinkService drinkService()=>drink.Invoke();


        public IOrderService orderService()=>order.Invoke();
        public IProductService productService() =>  product.Invoke();
    }
}
