using System.Collections.Generic;
using System.Linq;

namespace Carl.Models
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal GrandTotal => Items.Sum(x => x.LineTotal);
    }
}