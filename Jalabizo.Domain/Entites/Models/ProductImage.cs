using Jalabizo.Domain.Entites.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jalabizo.Domain.Entites.Models
{
    public class ProductImage : Entity<int>
    {
        public int ProductId { get; set; }
        public string ImageUrl { get; set; }

        // Navigation property
        public Product Product { get; set; }
    }
}
