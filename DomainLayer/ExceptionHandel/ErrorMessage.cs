using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ExceptionHandel
{
    public class ErrorMessage
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = null!;
    }
}
