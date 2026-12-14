using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Voltex.Core.Entities.Product
{
    public class Product:BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; } = 0;
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public int CategoryId { get; set; }

        //Nav
        public virtual Category category { get; set; }
        public virtual ICollection<Image> images { get; set; }
    }
}
