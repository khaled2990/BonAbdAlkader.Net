using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Abstraction;
using ServicesLayer.Dto.Basket;
using ServicesLayer.Dto.Orders;
using System.Security.Claims;

namespace BinAbdElkader.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketController:ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public BasketController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasket()
        { 
          
                if (User.Identity!.IsAuthenticated)
                {
                    var userid=User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                    var basket = await _serviceManager.basketService().GetBasketByUserId(userid);
                    return Ok(basket);
                }
                else
                {

                    var guestId = Request.Cookies["GuestId"];

    


                    var basket = await _serviceManager.basketService().GetBasketByUserId(guestId);

                    //Console.WriteLine($"POST GuestId: {guestId}");
                    return Ok(basket);
                }
           
        }
        //[Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateOrUpdateBasket(BasketDto basketDto)
        {
            
                if (User.Identity!.IsAuthenticated)
                {
                    var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    await _serviceManager.basketService().SetBasket(basketDto, userid!);
                    return NoContent();
                }
                else
                {
                    var guestId = Request.Cookies["GuestId"];
                    if (guestId == null)
                    {
                        guestId = Guid.NewGuid().ToString();
                        Response.Cookies.Append("GuestId", guestId,
                            new CookieOptions
                            {
                                HttpOnly = true,
                                Secure = true,
                                SameSite = SameSiteMode.None,
                                Expires = DateTimeOffset.UtcNow.AddDays(7),
                                IsEssential = true
                            });
                    }
                    await _serviceManager.basketService().SetBasket(basketDto, guestId);
                    return NoContent();

                }
           
        }
        //[Authorize]
        [HttpDelete]
        public async Task<ActionResult> DeleteBasket()
        {
           
                if (User.Identity!.IsAuthenticated)
                {
                    var userid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                    await _serviceManager.basketService().DeleteBasket(userid);
                    return NoContent();
                }
                else
                {
                    var guestId = Request.Cookies["GuestId"];
                    await _serviceManager.basketService().DeleteBasket(guestId!);
                    return NoContent();
                }
           
        }
    }
}
