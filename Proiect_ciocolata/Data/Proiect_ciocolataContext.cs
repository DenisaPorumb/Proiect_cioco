using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Proiect_ciocolata.Models;

namespace Proiect_ciocolata.Data
{
    public class Proiect_ciocolataContext : DbContext
    {
        public Proiect_ciocolataContext (DbContextOptions<Proiect_ciocolataContext> options)
            : base(options)
        {
        }

        public DbSet<Proiect_ciocolata.Models.Category> Category { get; set; } = default!;

        public DbSet<Product> Product { get; set; } = default!;
        public DbSet<SalesPerson> SalesPerson { get; set; } = default!;
        public DbSet<Country> Country { get; set; } = default!;
        public DbSet<Sale> Sale { get; set; } = default!;
    }
}
