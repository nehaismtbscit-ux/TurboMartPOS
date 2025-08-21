using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TurboMartPOS.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Quantity { get; set; } // e.g., "1kg", "1l", "1bottle", "1bar"
        public decimal Price { get; set; }
        public string Stock { get; set; }
    }
}
