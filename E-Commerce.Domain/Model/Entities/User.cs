using E_Commerce.Domain.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Entities
{
    public class User : BaseEntity
    {
        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string PasswordSalt {  get; set; } = string.Empty;

        public Role Role { get; set; } = Role.User; 
        
        public Cart? Cart { get; set; }

        public ICollection<Address>? Addresses { get; set; }    

        public ICollection<Order>? Orders { get; set; } 

    }
}
