using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Abstraction
{
    public interface IServiceManager
    {
        IProductService productService();
        IAuthenticationService authenticationService();
        IBasketService basketService();
        IBeanService beanService();
        ICategoryService categoryService();
        IDeliveryService deliveryService();
        IDrinkService drinkService();
        IOrderService orderService();
    }
}
