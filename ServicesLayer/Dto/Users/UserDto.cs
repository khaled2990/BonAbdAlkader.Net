using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Users
{
    public class UserDto
    {
        public string token { get; set; } = null!;
        public string id { get; set; } = null!;
        public string? name { get; set; }
        public string? role { get; set; }

    }
}
