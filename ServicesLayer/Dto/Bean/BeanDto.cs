using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Bean
{
    public class BeanDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
