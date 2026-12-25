using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ExceptionHandel
{
    public sealed class OrderNotFoundEception(Guid id):NotFoundException($"Order Wtih Id {id} Is Not Found")
    {
    }
}
