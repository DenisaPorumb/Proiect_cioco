using Microsoft.EntityFrameworkCore;
using Proiect_ciocolata.Models;
using Proiect_ciocolata.Data;
using Microsoft.Extensions.DependencyInjection;
namespace Proiect_ciocolata.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new Proiect_ciocolataContext(serviceProvider.GetRequiredService<DbContextOptions<Proiect_ciocolataContext>>()))
            {

                if (context.Sale.Any())
                {
                    return;
                }

                var categories = new Category[]
                 {
                new Category { Name = "Dark Chocolate" },
                new Category { Name = "Milk Chocolate" },
                new Category { Name = "White Chocolate" }
                 };
                context.Category.AddRange(categories);
                context.SaveChanges();

                var products = new Product[]
                {
                new Product { Name = "85% Dark Bars", CategoryId = categories[0].Id },
                new Product { Name = "Milk Bars", CategoryId = categories[1].Id },
                new Product { Name = "White Choc", CategoryId = categories[2].Id }
                };
                context.Product.AddRange(products);
                context.SaveChanges();

                var salesPeople = new SalesPerson[]
                {
                new SalesPerson { Name = "Dennison Crosswaite" },
                new SalesPerson { Name = "Karlen McCaffrey" }
                };
                context.SalesPerson.AddRange(salesPeople);
                context.SaveChanges();

                var countries = new Country[]
                {
                new Country { Name = "Australia" },
                new Country { Name = "India" }
                };
                context.Country.AddRange(countries);
                context.SaveChanges();

                context.Sale.Add(new Sale
                {
                    SaleDate = DateTime.Parse("2022-01-10"),
                    Amount = 500m,
                    BoxesShipped = 10,
                    ProductId = products[0].Id,
                    SalesPersonId = salesPeople[0].Id,
                    CountryId = countries[0].Id
                });

                context.SaveChanges();
            }
        }
    }
}
