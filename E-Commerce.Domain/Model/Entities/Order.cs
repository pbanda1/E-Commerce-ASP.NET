using E_Commerce.Domain.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Entities
{
    public class Order : BaseEntity
    {
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.Created;

        public decimal TotalAmount { get; set; }   

        public int UserId { get; set; } 

        public User? User { get; set; }   // user  1 <-> N order 
        
        public int AddressId { get; set; }

        public Address? Address { get; set; }

        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
