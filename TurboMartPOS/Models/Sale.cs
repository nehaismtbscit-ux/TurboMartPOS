using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using TurboMartPOS.Models;

namespace TurboMartPOS.Models
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }
        public string CustomerName { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public string Quantity { get; set; } // was: int Quantity
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        public decimal VAT { get; set; }
        public decimal Total { get; set; }
        public decimal Payment { get; set; }
        public decimal Change { get; set; }
        public DateTime SaleDate { get; set; }
    }
}

