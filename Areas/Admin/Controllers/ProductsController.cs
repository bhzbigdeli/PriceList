using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PriceList.Areas.Admin.Models;
using PriceList.Data;
using PriceList.Data.Entities;

namespace PriceList.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]")]
    public class ProductsController : Controller
    {
        private readonly DatabaseContext _context;

        public ProductsController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Admin/Products
        [Route("[action]")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }

        // GET: Admin/Products/Details/5
        [Route("[action]")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Admin/Products/Create
        [Route("[action]")]
        public IActionResult Create()
        {
            List<CheckBoxModel> productCategories = _context.ProductCategories.Select(c => new CheckBoxModel { Id = c.Id, Title = c.Title, Value = false}).ToList();
            ViewBag.ProductCategories = productCategories;
            return View();
        }

        // POST: Admin/Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("[action]")]
        public async Task<IActionResult> Create([Bind("Title,ProductPropertiesAnswers,Id,ProductCategories")] ProductViewModel product)
        {
            var rawProductCategories = _context.ProductCategories.ToList();
            List<CheckBoxModel> productCategories = rawProductCategories.Select(c => new CheckBoxModel { Id = c.Id, Title = c.Title, Value = false }).ToList();
            if (ModelState.IsValid)
            {

                var objeToAdd = new Product
                {
                    Title = product.Title,
                    ProductPropertiesAnswers = product.ProductPropertiesAnswers,
                    ProductCategories = product.ProductCategories.Select(c => rawProductCategories.Find(d => d.Id == c.Id)).ToList()
                };
                _context.Add(objeToAdd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            ViewBag.ProductCategories = productCategories;
            return View(product);
        }

        // GET: Admin/Products/Edit/5
        [Route("[action]")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.Include(c => c.ProductCategories).FirstOrDefaultAsync(c => c.Id == id);
            var rawProductCategories = _context.ProductCategories.ToList();
            List<CheckBoxModel> productCategories = rawProductCategories.Select(c => 
            new CheckBoxModel { 
                Id = c.Id,
                Title = c.Title,
                Value = product.ProductCategories.Find(d => d.Id == c.Id) != null ? true : false }).ToList();
            ViewBag.ProductCategories = productCategories;
            var model = new ProductViewModel
            {
                CreatedDate = product.CreatedDate,
                LastUpdateDate = product.LastUpdateDate,
                Title = product.Title,
                ProductPropertiesAnswers = product.ProductPropertiesAnswers,
                ProductCategories = productCategories
            };
            if (product == null)
            {
                return NotFound();
            }
            return View(model);
        }

        // POST: Admin/Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("[action]")]
        public async Task<IActionResult> Edit(int id, [Bind("Title,ProductPropertiesAnswers,Id,CreatedDate,LastUpdateDate,ProductCategories")] ProductViewModel product)
        {
            if (id != product.Id)
            {
                return NotFound();
            } 
            if (ModelState.IsValid)
            {
                var idList = product.ProductCategories.Where(c => c.Value == true).Select( i => i.Id).ToList();
                var pcList = _context.ProductCategories.Where(i => idList.Contains(i.Id));
                var objToUpdate = await _context.Products.Include(c => c.ProductCategories).FirstOrDefaultAsync(c => c.Id == product.Id);
                objToUpdate.Title = product.Title;
                objToUpdate.ProductPropertiesAnswers = product.ProductPropertiesAnswers;
                objToUpdate.ProductCategories = pcList.ToList();
           
                try
                {
                    _context.Update(objToUpdate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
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
            return View(product);
        }

        // GET: Admin/Products/Delete/5
        [Route("[action]")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Route("[action]")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
