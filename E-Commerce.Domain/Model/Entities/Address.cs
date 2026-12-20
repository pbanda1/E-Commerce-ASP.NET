using E_Commerce.Domain.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Model.Entities
{
    public class Address : BaseEntity
    {
        public string Street { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty; //dodati https konekciju na vanjski api za gradove world cities

        public string PostalCode { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public AddressType AddressType { get; set; } = AddressType.Private;
        
        /// <summary>
        /// //////////
        /// </summary>
        public User? User { get; set; }
        public int UserId { get; set; } // 1:N relation User - Adres
    }
}
