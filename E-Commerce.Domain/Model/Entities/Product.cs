using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; } 

        public decimal Price { get; set; } //vazeca cijena

        //ovo postavlja Admin, od 17.11. uvodi se prikazivanje stare i nove cijene
        public decimal? BasePrice { get; set; }  // bazna cijena

        public decimal? LowestPrice30Days { get; set; } //najniza u 30 dana prije snizenja



        public int StockQuantity { get; set; }

        public int CategoryId { get; set; } //vise kategorija vezano je  (product (N): (1): cat)

        public Category? Category { get; set; }

        public ICollection<CartItem>? CartItems { get; set; }

        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
