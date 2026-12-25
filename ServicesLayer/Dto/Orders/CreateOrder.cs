using System.ComponentModel.DataAnnotations;
namespace ServicesLayer.Dto.Orders
{
    public class CreateOrder
    {
        public Guid DeliveryId { get; set; }
        [Phone]
        public string PhoneNumber { get; set; } = null!;
        public string Name { get; set; }=null!;
        public string Address { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal DeliveryPrice { get; set; }
    }
}
