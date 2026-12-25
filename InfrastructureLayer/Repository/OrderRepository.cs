using DomainLayer.Contract;
using DomainLayer.Entity;
using DomainLayer.Enum;
using DomainLayer.ExceptionHandel;
using InfrastructureLayer.Database;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repository
{
    internal class OrderRepository : IOrderRepository
    {
        private readonly BonDbContext _dbContextBin;

        public OrderRepository(BonDbContext dbContextBin)
        {
            _dbContextBin = dbContextBin;
        }
        public async Task AddOrder(Order order , Guid deliveryId)
        {
            var products = await _dbContextBin.Products.ToListAsync();
            var productIds = products.Select(p => p.Id).ToHashSet();
            decimal total = 0 , PriceSpiced=0 ;
           
            foreach (var item in order.OrderItems)
            {
                if (item.ProductId.HasValue &&
                    productIds.Contains(item.ProductId.Value))
                {
                    var product=products.Where(p=>p.Id== item.ProductId.Value).FirstOrDefault();
                    item.ProductName = product!.Name!;
                    item.Price = product!.Price;
                    item.PictureUrl=product.PictureUrl;
                    switch(item.CoffeeWeight)
                    {
                        case CoffeeWeight.KILO:
                            item.Price=product.Price;
                            PriceSpiced = 1m;
                            break;
                        case CoffeeWeight.HAIF_KILO:
                            item.Price=(product.Price)/2;
                            PriceSpiced = 1m / 2;
                            break;
                        case CoffeeWeight.QUARTER_KILO:
                            item.Price=(product.Price)/4;
                            PriceSpiced = 1m / 4;
                            break;
                        case CoffeeWeight.EIGHTH_KILO:
                            item.Price=(product.Price)/8;
                            PriceSpiced = 1m / 8;
                            break;
                        default:
                            throw new Exception("CoffeeWeight Not Found");

                    }
                    switch (item.CoffeeVariant)
                    {
                        case CoffeeVariant.Spiced:
                            item.PriceVariant= product.SpicedPrice * PriceSpiced;
                            break;
                        case CoffeeVariant.Plain:
                            break;
                        default:
                            throw new Exception("CoffeeWeight Not Found"); 

                    }
                    total+= ((item.Price+item.PriceVariant)*item.Quantity);
                    continue;
                }
                throw new ProductNotFoundException(item.ProductId);
            }

            var delivery =await  _dbContextBin.DeliveryMethods.FindAsync(deliveryId);
            if(delivery is null)
            {
                throw new DeliveryNotFoundEception(deliveryId);
            }
           
            order.DeliveryMethod = delivery;
            order.SubTotal=total;
            
            await _dbContextBin.AddAsync(order);
            await _dbContextBin.SaveChangesAsync();
        }

      

        public async Task<IEnumerable<Order>> GetAllOrders()
        {
            var orders = await _dbContextBin.Orders
                       .Include(o => o.User)
                       .Include(o => o.OrderItems)
                       .Include(o=>o.DeliveryMethod)
                       .ToListAsync();

            return orders; 
        }

        public async Task<Order?> GetOrder(Guid id)
        {
            var order = await _dbContextBin.Orders
                       .Include(o=>o.DeliveryMethod)
                       .Include(o => o.OrderItems)
                       .ThenInclude(oi => oi.Product)
                       .FirstOrDefaultAsync(o=>o.Id==id);
            if (order is null) throw new Exception("Order Not Found");

            return order;
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserId(bool IsUser,string userId)
        {
            if (IsUser)
            {
                var orders = await _dbContextBin.Orders.Where(x=>x.UserId==userId)
                     .Include(o => o.DeliveryMethod)
                     .Include(o => o.OrderItems)
                     .ThenInclude(oi => oi.Product)
                     .ToListAsync();
                return orders;
            }
            else
            {
                var orders = await _dbContextBin.Orders.Where(x => x.GuestId == userId)
                  .Include(o => o.DeliveryMethod)
                  .Include(o => o.OrderItems)
                  .ThenInclude(oi => oi.Product)
                  .ToListAsync();
                return orders;
            }
        }

        public async Task UpdateOrderStatus(Order order, OrderStatus orderStatus)
        {
          
            order.OrderStatus= orderStatus;
            await _dbContextBin.SaveChangesAsync();
        }
    }
}
