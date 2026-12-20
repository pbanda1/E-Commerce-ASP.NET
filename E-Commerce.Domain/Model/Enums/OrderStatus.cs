using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Enums
{
    public enum OrderStatus
    {
        Created = 1, 
        Paid = 2, 
        Sent = 3,
        Delivered = 4, 
        Canceled = 5
    }
}
