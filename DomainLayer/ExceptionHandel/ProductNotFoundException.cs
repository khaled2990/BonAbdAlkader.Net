using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ExceptionHandel
{
    public sealed class ProductNotFoundException(Guid? id) : NotFoundException($"Product With Id {id} Is Not Found")
    {

    }
}
