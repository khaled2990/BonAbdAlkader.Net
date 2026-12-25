using DomainLayer.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entity
{
    //TODO
    public class Order:BaseEntity
    {
       

        [Phone]
        public string PhoneNumber { get; set; } = null!;

        public string Address { get; set; } = null!;
        public decimal SubTotal { get; set; }
        public string? ProductDescription { get; set; }
        public DateTime? DateCreated { get; set; }= DateTime.Now;
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;//required migration

        public ICollection<OrderItem> OrderItems { get; set; } = [];

        [ForeignKey(nameof(User))]
        public string? UserId { get; set; }
        public string? GuestId { get; set; }
        public string GuestName { get; set; } = null!;
        public User? User { get; set; }
        public Guid DeliveryMethodId { get; set; }
        public DeliveryMethod DeliveryMethod { get; set; } = null!;
        public decimal GetTotal() => SubTotal + DeliveryMethod.Price;

    }
}
