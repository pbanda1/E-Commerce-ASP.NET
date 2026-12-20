using E_Commerce.Domain.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Interfaces
{
    public interface ICartRepository
    {
        Cart? GetByUserId(int userId);
        Cart Create(Cart cart);
        CartItem? GetItem(int cartId, int productId);
        CartItem AddItem(CartItem item);
        CartItem? UpdateItem(int cartId, int productId, int quantity); 
        CartItem? DeleteItem(int cartId, int productId);    
  
    }
}
