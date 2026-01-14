using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Proiect_ciocolata.Models
{
    public class SalesPerson
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Sale>? Sales { get; set; }
    }
}
