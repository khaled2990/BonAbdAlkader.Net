using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ExceptionHandel
{
    public sealed class DeliveryNotFoundEception(Guid id) : NotFoundException($"Delivary Wtih Id {id} Is Not Found")
    {
    }
}
