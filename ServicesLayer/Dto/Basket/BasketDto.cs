using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Basket
{
    public class BasketDto
    {
        public List<BasketItemDto> basketItemDtos { get; set; } = [];
    }
}
