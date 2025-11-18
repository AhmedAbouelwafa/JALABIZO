using Jalabizo.Domain.Entites.Base;
using Jalabizo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jalabizo.Domain.Entites.Models
{
    public class Product : Entity<int>
    {
        public string Name { get; set; }
        public string? Name_en { get; set; }
        public string? Description { get; set; }
        public string? Description_en { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public int ViewCount { get; set; }
        public int SalesCount { get; set; }

        public decimal DiscountPercentage { get; set; }
        public decimal DiscountedPrice => Price - Price * DiscountPercentage / 100;

        public ProductSize Size { get; set; }
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}
