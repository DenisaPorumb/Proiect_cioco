using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_ciocolata.Data;
using Proiect_ciocolata.Models;

namespace Proiect_ciocolata.Controllers
{
    public class SalesController : Controller
    {
        private readonly Proiect_ciocolataContext _context;

        public SalesController(Proiect_ciocolataContext context)
        {
            _context = context;
        }

        // GET: Sales
        public async Task<IActionResult> Index(string sortOrder, string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["DateSortParm"] = String.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
            ViewData["AmountSortParm"] = sortOrder == "Amount" ? "amount_desc" : "Amount";

            var sales = from s in _context.Sale
                        .Include(s => s.Country)
                        .Include(s => s.Product)
                        .Include(s => s.SalesPerson)
                         select s;

            if (!String.IsNullOrEmpty(searchString))
            {
                sales = sales.Where(s => s.Product.Name.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "date_desc":
                    sales = sales.OrderByDescending(s => s.SaleDate);
                    break;
                case "Amount":
                    sales = sales.OrderBy(s => s.Amount);
                    break;
                case "amount_desc":
                    sales = sales.OrderByDescending(s => s.Amount);
                    break;
                default:
                    sales = sales.OrderBy(s => s.SaleDate);
                    break;
            }

            return View(await sales.AsNoTracking().ToListAsync());
        }

        // GET: Sales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sale
                .Include(s => s.Country)
                .Include(s => s.Product)
                .Include(s => s.SalesPerson)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // GET: Sales/Create
        public IActionResult Create()
        {
            ViewData["CountryId"] = new SelectList(_context.Country, "Id", "Name");
            ViewData["ProductId"] = new SelectList(_context.Product, "Id", "Name");
            ViewData["SalesPersonId"] = new SelectList(_context.SalesPerson, "Id", "Name");
            return View();
        }

        // POST: Sales/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SaleDate,Amount,BoxesShipped,ProductId,SalesPersonId,CountryId")] Sale sale)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sale);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CountryId"] = new SelectList(_context.Country, "Id", "Name", sale.CountryId);
            ViewData["ProductId"] = new SelectList(_context.Product, "Id", "Name", sale.ProductId);
            ViewData["SalesPersonId"] = new SelectList(_context.SalesPerson, "Id", "Name", sale.SalesPersonId);
            return View(sale);
        }

        // GET: Sales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sale.FindAsync(id);
            if (sale == null)
            {
                return NotFound();
            }
            ViewData["CountryId"] = new SelectList(_context.Country, "Id", "Name", sale.CountryId);
            ViewData["ProductId"] = new SelectList(_context.Product, "Id", "Name", sale.ProductId);
            ViewData["SalesPersonId"] = new SelectList(_context.SalesPerson, "Id", "Name", sale.SalesPersonId);
            return View(sale);
        }

        // POST: Sales/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SaleDate,Amount,BoxesShipped,ProductId,SalesPersonId,CountryId")] Sale sale)
        {
            if (id != sale.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sale);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SaleExists(sale.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CountryId"] = new SelectList(_context.Country, "Id", "Name", sale.CountryId);
            ViewData["ProductId"] = new SelectList(_context.Product, "Id", "Name", sale.ProductId);
            ViewData["SalesPersonId"] = new SelectList(_context.SalesPerson, "Id", "Name", sale.SalesPersonId);
            return View(sale);
        }

        // GET: Sales/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sale
                .Include(s => s.Country)
                .Include(s => s.Product)
                .Include(s => s.SalesPerson)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // POST: Sales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sale = await _context.Sale.FindAsync(id);
            if (sale != null)
            {
                _context.Sale.Remove(sale);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SaleExists(int id)
        {
            return _context.Sale.Any(e => e.Id == id);
        }
    }
}
