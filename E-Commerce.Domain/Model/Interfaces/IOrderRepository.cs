using E_Commerce.Domain.Model.Entities;
using E_Commerce.Domain.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Interfaces
{
    public interface IOrderRepository
    {
        List<Order> GetAll();   //admin 
        List<Order> GetByUserId(int userId); //my orders

        Order? GetById(int id); //sa stavkama

        Order Checkout(Order order, int cartId); 

        Order? UpdateStatus(int id, OrderStatus status);

    }
}
