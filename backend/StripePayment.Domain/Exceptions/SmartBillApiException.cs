using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StripePayment.Domain.Exceptions
{
    public class SmartBillApiException : Exception
    {
        public SmartBillApiException(string message) : base(message) { }
        public SmartBillApiException(string message, Exception inner) : base(message, inner) { }
    }
}
