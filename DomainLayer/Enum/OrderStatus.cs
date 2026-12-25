using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Enum
{
    public enum OrderStatus:byte
    {
        Pending = 1,
        PaymentRecevied = 2,
        PaymentFailed = 3,
        Done=4
    }
}
