using System;
using System.Collections.Generic;
using System.Text;

namespace Voltex.Core.Entities.Cart
{
    public class Cart:BaseEntity<string>
    {
        public ICollection<CartItem> Items { get; set; } = [];
    }
}
