using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    public enum OrderStatus
    {
        Placed,
        Confirmed,
        Preparing,
        Ready,
        Dispatched,
        InTransit,
        Delivered,
        Cancelled
    }
}
