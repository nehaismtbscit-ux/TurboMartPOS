using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TurboMartPOS.Models
{

    public class CustomerSales
    {
        [Key]
        public int CustomerId { get; set; }  // Auto-generated

        public string CustomerName { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }
    }
}
