using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ExceptionHandel
{
    public sealed class DrinkNotFoundEception(Guid id) : NotFoundException($"Drink Wtih Id {id} Is Not Found")
    {
    }
}
