using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
namespace Proiect_ciocolata.Models
{
    public class Sale
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime SaleDate { get; set; }
        public decimal Amount { get; set; }
        public int BoxesShipped { get; set; }

        [Display(Name = "Product")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Display(Name = "Sales Person")]
        public int SalesPersonId { get; set; }
        public SalesPerson? SalesPerson { get; set; }

        [Display(Name = "Country")]
        public int CountryId { get; set; }
        public Country? Country { get; set; }
    }
}
