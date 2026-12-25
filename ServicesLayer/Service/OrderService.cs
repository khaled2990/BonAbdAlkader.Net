using ServicesLayer.Abstraction;
using DomainLayer.Contract;
using DomainLayer.Dto.Orders;
using DomainLayer.Entity;
using DomainLayer.Enum;
using ServicesLayer.Dto.Orders;
using AutoMapper;
using DomainLayer.ExceptionHandel;


namespace ServicesLayer.Service
{
    internal class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IBasketReoository _basketReoository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository orderRepository ,
            IBasketReoository basketReoository , 
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _basketReoository = basketReoository;
            _mapper = mapper;
        }
        public async Task AddOrder(bool IsUser, string? userId , CreateOrder createOrder)
        {
            if (userId is null) throw new UserNotFoundException();

            var orderBasket =await _basketReoository.GetBasketByUserId(userId);
            if (orderBasket is null) throw new BasketNotFoundEception(userId);

            List<OrderItem> items = [];
            foreach (var item in orderBasket.basketItem)
            {
                items.Add(new OrderItem
                {
                    Quantity = item.Quantity,
                    Price = item.Price,
                    ProductId = item.ProuctId,
                    CoffeeVariant = item.CoffeeVariant,
                    CoffeeWeight = item.CoffeeWeight
                });
            }

            Order order;
            if (IsUser)
            {
               order = new Order
                {
                    UserId = userId,
                    Address = createOrder.Address,
                    PhoneNumber = createOrder.PhoneNumber,
                    ProductDescription = createOrder.Description,
                    OrderItems = items,
                    GuestName=createOrder.Name
                };
            }
            else
            {
                order = new Order
                {
                    GuestId = userId,
                    Address = createOrder.Address,
                    PhoneNumber = createOrder.PhoneNumber,
                    ProductDescription = createOrder.Description,
                    OrderItems = items,
                    GuestName = createOrder.Name

                };
            }
            await _orderRepository.AddOrder(order , createOrder.DeliveryId);
            await _basketReoository.DeleteBasket(userId);
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrders()
        {
            var orders= await _orderRepository.GetAllOrders();
            //List<OrderDto> orderDtos = [];
            //orderDtos = orders.Select(order => new OrderDto
            //{
            //    Id = order.Id,
            //    PhoneNumber = order.PhoneNumber,
            //    Email = order.User.Email!,
            //    Address = order.Address,
            //    SubTotal = order.SubTotal,
            //    Total = order.GetTotal(),
            //    ProductDescription = order.ProductDescription,
            //    OrderStatus = order.OrderStatus.ToString(),
            //    DeliveryPrice = order.DeliveryMethod.Price,
            //    AreaSpace=order.DeliveryMethod.AreaSpace,
            //    orderItemDtos = order.OrderItems.Select(item => new OrderItemDto
            //    {
            //        PictureUrl = item.PictureUrl,
            //        Price = item.Price,
            //        PriceVariant = item.PriceVariant,
            //        ProductName = item.ProductName,
            //        Quantity = item.Quantity,
            //        CoffeeVariant = item.CoffeeVariant.ToString(),
            //        CoffeeWeight = item.CoffeeWeight.ToString()
            //    }).ToList()
            //}).ToList();
            var orderDtos=_mapper.Map<IEnumerable<OrderDto>>(orders);
            return orderDtos;
        }

        public async Task<OrderDto> GetOrderById(Guid id)
        {
            var order = await _orderRepository.GetOrder(id);
            if (order is null) throw new OrderNotFoundEception(id);
            //return new OrderDto
            //{
            //    Id = order.Id,
            //    PhoneNumber = order.PhoneNumber,
            //    Email = order.User.Email!,
            //    Address = order.Address,
            //    SubTotal = order.SubTotal,
            //    Total= order.GetTotal(),
            //    ProductDescription = order.ProductDescription,
            //    OrderStatus = order.OrderStatus.ToString(),
            //    DeliveryPrice = order.DeliveryMethod.Price,
            //    AreaSpace=order.DeliveryMethod.AreaSpace,
            //    orderItemDtos = order.OrderItems.Select(item => new OrderItemDto
            //    {
            //        PictureUrl = item.PictureUrl,
            //        Price = item.Price,
            //        PriceVariant = item.PriceVariant,
            //        ProductName = item.ProductName,
            //        Quantity = item.Quantity,
            //        CoffeeVariant = item.CoffeeVariant.ToString(),
            //        CoffeeWeight = item.CoffeeWeight.ToString()
            //    }).ToList()
            //};
            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByUserId(bool IsUser, string? id)
        {
            if (id is null) throw new UserNotFoundException();

            var orders =await _orderRepository.GetOrdersByUserId(IsUser,id);
            //List<OrderDto> orderDtos = [];
            //orderDtos = orders.Select(order => new OrderDto
            //{
            //    Id = order.Id,
            //    Name=order.User.DisPlayName!,
            //    PhoneNumber = order.PhoneNumber,
            //    Email = order.User.Email!,
            //    Address = order.Address,
            //    SubTotal = order.SubTotal,
            //    Total = order.GetTotal(),
            //    ProductDescription = order.ProductDescription,
            //    OrderStatus = order.OrderStatus.ToString(),
            //    DeliveryPrice = order.DeliveryMethod.Price,
            //    AreaSpace=order.DeliveryMethod.AreaSpace,

            //    orderItemDtos = order.OrderItems.Select(item => new OrderItemDto
            //    {
            //        PictureUrl = item.PictureUrl,
            //        Price = item.Price,
            //        PriceVariant = item.PriceVariant,
            //        ProductName = item.ProductName,
            //        Quantity = item.Quantity,
            //        CoffeeVariant = item.CoffeeVariant.ToString(),
            //        CoffeeWeight = item.CoffeeWeight.ToString()
            //    }).ToList()
            //}).ToList();
            //return orderDtos;
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task UpdateOrderStatus(Guid id, OrderStatus orderStatus)
        {
            var order=await _orderRepository.GetOrder(id);
            if (order is null) throw new OrderNotFoundEception(id);
           await _orderRepository.UpdateOrderStatus(order, orderStatus);
        }
    }
}
