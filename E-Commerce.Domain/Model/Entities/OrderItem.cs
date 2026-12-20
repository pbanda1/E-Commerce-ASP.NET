using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Entities
{
    public class OrderItem 
        //M:N 3NF tabela Order <-> Product, bez BaseEntity
    { 
        public int OrderId { get; set; }    

        public Order? Order { get; set; }   

        public int ProductId { get; set; }

        public int Quantity { get; set; }
        public Product? Product { get; set; }   

        public decimal UnitPrice {  get; set; } 
        //cijena u trenutku kupnje 
    }
}
