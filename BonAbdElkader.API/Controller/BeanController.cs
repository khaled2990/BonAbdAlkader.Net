using ServicesLayer.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Dto.Bean;

namespace BinAbdElkader.API.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BeanController:ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public BeanController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BeanDto>>> GetAllBeans()
        {
          
                var beans = await _serviceManager.beanService().GetAllBean();
                return Ok(beans);
           
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<BeanDto>> GetBeanById(Guid id)
        {
           
                var bean = await _serviceManager.beanService().GetBeanById(id);
                return Ok(bean);
           
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPost]
        public async Task<ActionResult> AddBean(CreateBean createBean)
        {
            
                await _serviceManager.beanService().AddBean(createBean);
                return Created();
           
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPatch]
        public async Task<ActionResult> UpdateBean(BeanDto beanDto)
        {
           
                await _serviceManager.beanService().UpdateBean(beanDto);
                return NoContent();
         
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBean(Guid id)
        {
           
                await _serviceManager.beanService().DeleteBean(id);
                return NoContent();
           
        }

    }
}
