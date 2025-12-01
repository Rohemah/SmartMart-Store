using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMart_Store
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public virtual ICollection<SalesRecord> SalesRecords { get; set; }
    }
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public virtual ICollection <SalesRecord> SalesRecords { get; set; }
    }
    public class SalesRecord
    {
        
        [Key]
        public int SaleId { get; set; }        // Primary Key
        public int CustomerId { get; set; }    // Foreign Key
        public int ProductId { get; set; }     // Foreign Key
        public DateTime SaleDate { get; set; }

        // Navigation Properties - singular names
        public virtual Customer Customer { get; set; }
        public virtual Product Product { get; set; }
    }
}
