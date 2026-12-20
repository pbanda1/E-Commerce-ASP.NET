using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Entities
{
    public class Cart : BaseEntity
    {
        public int UserId { get; set; }

        public User? User { get; set; } // 1:1 user - cart

        public ICollection<CartItem>? CartItems { get; set; }

    }
}
