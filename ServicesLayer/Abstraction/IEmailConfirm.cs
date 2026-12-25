using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Abstraction
{
    public interface IEmailConfirm
    {
        Task SendEmail(string to, string subject, string body);
    }
}
