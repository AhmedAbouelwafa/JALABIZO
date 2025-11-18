using Jalabizo.Domain.Entites.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jalabizo.Domain.Entites.Models
{
    public class CartItem : Entity<int>
    {
        public int Quantity { get; set; } = 1; // Default quantity is 1
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;


        #region Navigation Properties
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public int CartId { get; set; }
        public virtual Cart Cart { get; set; }

        #endregion
    }
}
