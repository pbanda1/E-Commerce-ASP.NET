using E_Commerce.Domain.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Interfaces
{
    public interface IProductRepository : ICrud<Product>
    {
        List<Product> GetByCategory(int categoryId);
    }
}
