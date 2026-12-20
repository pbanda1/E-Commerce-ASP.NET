using E_Commerce.Domain.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Interfaces
{
    public interface IAddressRepository : ICrud<Address>
    {
           List<Address> GetByUserId(int userId);   
    }
}
