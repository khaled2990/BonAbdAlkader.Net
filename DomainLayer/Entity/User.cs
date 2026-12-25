using Microsoft.AspNetCore.Identity;


namespace DomainLayer.Entity
{
    public class User:IdentityUser
    {
        public string? DisPlayName { get; set; }

        public ICollection<Order> Orders { get; set; } = [];
    }
}
