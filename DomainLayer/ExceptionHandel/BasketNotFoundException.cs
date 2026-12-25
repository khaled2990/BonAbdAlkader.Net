using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ExceptionHandel
{
    public sealed class BasketNotFoundEception(string id) : NotFoundException($"Basket Wtih Id {id} Is Not Found")
    {
    }
}
