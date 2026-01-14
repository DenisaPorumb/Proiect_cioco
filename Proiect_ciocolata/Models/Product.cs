using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Proiect_ciocolata.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; } 

        public Category? Category { get; set; }
        public ICollection<Sale>? Sales { get; set; }
    }
}
