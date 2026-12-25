
using ServicesLayer.Dto.Delivery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Abstraction
{
    public interface IDeliveryService
    {
        Task<IEnumerable<DeliveryDto>> GetAllDelivery();
        Task<DeliveryDto> GetDeliveryById(Guid id);
        Task DeleteDelivery(Guid id);
        Task UpdateDelivery(DeliveryDto deliveryDto);
        Task AddDelivery(CreateDelivery createDelivery);
    }
}
