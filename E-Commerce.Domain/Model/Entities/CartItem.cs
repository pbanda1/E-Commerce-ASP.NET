using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Entities
{
    public class CartItem  //M:N <-> Cart : Product
    {
        public int CartId { get; set; }

        public Cart? Cart { get; set; } 

        public int ProductId { get; set; }

        public Product? Product { get; set; }   

        public int Quantity { get; set; }
    }
}
