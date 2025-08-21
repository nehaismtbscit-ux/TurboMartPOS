using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TurboMartPOS.Models
{
    public class SalesReport
    {
        [Key]
        public int SalesReportId { get; set; } // Keep as PK and IDENTITY
        public DateTime GeneratedOn { get; set; }
        public decimal TotalSales { get; set; }
        public string GeneratedBy { get; set; } // Just a property, not a key
    }

    // public class SalesReportDetail
    // {
    //     [Key, Column(Order = 0)]
    //     public int SalesReportId { get; set; }
    //     [Key, Column(Order = 1)]
    //     public int SaleId { get; set; }
    //     public virtual SalesReport SalesReport { get; set; }
    //     public virtual Sale Sale { get; set; }
    // }
}