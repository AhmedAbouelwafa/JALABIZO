using Jalabizo.Domain.Entites.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jalabizo.Domain.Entites.Models
{
    public class Category : Entity<int>
    {
        public string Name { get; set; } 
        public string? Name_en { get; set; } 
        public string? Description { get; set; } 
        public string? Description_en { get; set; } 


        #region Navigation Properties
        public int? ParentCategoryId { get; set; } 
        public virtual Category? ParentCategory { get; set; } // parent category if existed
        public virtual ICollection<Category>? SubCategory { get; set; } = new List<Category>(); // subcategories of this category if existed
        
        public virtual ICollection<Product>? Products { get; set; } = new List<Product>(); // products in this category
        #endregion

    }
}
