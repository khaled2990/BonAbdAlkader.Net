using ServicesLayer.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Dto.Delivery;

namespace BinAbdElkader.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveryController:ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public DeliveryController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeliveryDto>>> GetAllDelivery()
        {
         
                var deliverys = await _serviceManager.deliveryService().GetAllDelivery();
                return Ok(deliverys);
          
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DeliveryDto>> GetDeliveryById(Guid id)
        {
           
                var delivery = await _serviceManager.deliveryService().GetDeliveryById(id);
                return Ok(delivery);
         
        }
        [Authorize(Roles = "admin,superadmin")]

        [HttpPost]
        public async Task<ActionResult> AddDelivery(CreateDelivery createDelivery)
        {
          
                await _serviceManager.deliveryService().AddDelivery(createDelivery);
                return Created();
          
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPut]
        public async Task<ActionResult> UpdateDelivery(DeliveryDto deliveryDto)
        {
           
                await _serviceManager.deliveryService().UpdateDelivery(deliveryDto);
                return NoContent();
        
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpDelete]
        public async Task<ActionResult> DeleteDelivery(Guid id)
        {
           
                await _serviceManager.deliveryService().DeleteDelivery(id);
                return NoContent();
           
        }

    }
}
