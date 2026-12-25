using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Abstraction;
using ServicesLayer.Dto.Drink;

namespace BonAbdElkader.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class DrinkController:ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public DrinkController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DrinkDto>>> GetAllDrink()
        {
          
                var drinkDto = await _serviceManager.drinkService().GetAllDrink();
                return Ok(drinkDto);
       
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DrinkDto>> GetDrinkById(Guid id)
        {
          
                var drinkDto = await _serviceManager.drinkService().GetDrinkById(id);
                return Ok(drinkDto);
           
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPost]
        public async Task<ActionResult> CreateDrink(CreateDrink createDrink)
        {
          
                await _serviceManager.drinkService().AddDrink(createDrink);
                return Created();
          
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDrink(Guid id)
        {
         
                await _serviceManager.drinkService().DeleteDrink(id);
                return NoContent();
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPut]
        public async Task<ActionResult> UpdateDrink(DrinkDto drinkDto)
        {
           
                await _serviceManager.drinkService().UpdateDrink(drinkDto);
                return NoContent();

        }
    }
}
