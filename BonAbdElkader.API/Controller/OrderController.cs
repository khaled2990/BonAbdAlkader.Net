using DomainLayer.Entity;
using DomainLayer.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Abstraction;
using ServicesLayer.Dto.Orders;
using System.Security.Claims;

namespace BinAbdElkader.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public OrderController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        //[Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateOrder(CreateOrder createOrder)
        {
       
                if (User.Identity!.IsAuthenticated)
                {
                    string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    await _serviceManager.orderService().AddOrder(true, userId!, createOrder);
                    return Ok();
                }
                else
                {
                    var guestId = Request.Cookies["GuestId"];
                 
                    await _serviceManager.orderService().AddOrder(false,guestId!, createOrder);
                    return Ok();
                }
        
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
        { 
                var orders = await _serviceManager.orderService().GetAllOrders();
                return Ok(orders);
           
        }
       
        //[Authorize]
        [HttpGet("UserOrders")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetCourentUserOrders()
        {
           
                if (User.Identity!.IsAuthenticated)
                {
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var order = await _serviceManager.orderService().GetOrdersByUserId(true,userId!);
                    return Ok(order);
                }
                else
                {
                    var guestId = Request.Cookies["GuestId"];

                var order = await _serviceManager.orderService().GetOrdersByUserId(false,guestId!);
                    return Ok(order);
                }
        
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPatch]
        public async Task<ActionResult> UpdateOrderStatus(Guid id, OrderStatus orderStatus)
        {

                await _serviceManager.orderService().UpdateOrderStatus(id, orderStatus);
                return NoContent();
        }
    }
}
