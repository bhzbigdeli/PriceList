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
    public class ProductCategoriesController : Controller
    {
        private readonly DatabaseContext _context;

        public ProductCategoriesController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Admin/ProductCategories
        [Route("[action]")]
        public async Task<IActionResult> Index()
        {
            var model = await _context.ProductCategories.Include(c=>c.Parentcategory).Include(c=>c.ChildProductCategoris).Select(c => new ProductCategoryViewModel
            {
                Title = c.Title,
                ParentCategoryId = c.ParentCategoryId,
                ProductPropertisQustions = c.ProductPropertisQustions,
                CreatedDate = c.CreatedDate,
                LastUpdateDate = c.LastUpdateDate,
                Id = c.Id,
                ParentCategory = c.Parentcategory,
                ChildProducCategories = c.ChildProductCategoris
            }).ToListAsync();
            return View(model);
        }

        // GET: Admin/ProductCategories/Details/5

        [Route("[action]")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(m => m.Id == id);
            ProductCategoryViewModel model = new ProductCategoryViewModel
            {
                Id = productCategory.Id,
                Title = productCategory.Title,
                ProductPropertisQustions = productCategory.ProductPropertisQustions,
                CreatedDate = productCategory.CreatedDate,
                LastUpdateDate = productCategory.LastUpdateDate,
                ParentCategoryId = productCategory.ParentCategoryId
            };
            if (productCategory == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [Route("[action]")]
        // GET: Admin/ProductCategories/Create
        public IActionResult Create()
        {
            var pcList = _context.ProductCategories.ToList() ;
            pcList.Add(new ProductCategory { Id =0 , Title ="دسته بندی ریشه", ProductPropertisQustions = string.Empty});
            pcList = pcList.OrderBy(c => c.Id).ToList();
            ViewBag.ProductCategories = new SelectList(pcList, "Id", "Title");
            return View();
        }

        [Route("[action]")]
        // POST: Admin/ProductCategories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,ParentCategoryId,ProductPropertisQustions,Id,CreatedDate,LastUpdateDate")] ProductCategoryViewModel productCategory)
        {
            if (ModelState.IsValid)
            {
                var model = new ProductCategory
                {
                    Title = productCategory.Title,
                    ParentCategoryId = productCategory.ParentCategoryId,
                    ProductPropertisQustions = productCategory.ProductPropertisQustions,
                };

                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var pcList = _context.ProductCategories.ToList();
            pcList.Add(new ProductCategory { Id = 0, Title = "دسته بندی ریشه", ProductPropertisQustions = string.Empty });
            pcList = pcList.OrderBy(c => c.Id).ToList();
            ViewBag.ProductCategories = new SelectList(pcList, "Id", "Title");
            return View(productCategory);
        }

        [Route("[action]")]
        // GET: Admin/ProductCategories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var pcList = _context.ProductCategories.ToList();
            pcList.Add(new ProductCategory { Id = 0, Title = "دسته بندی ریشه", ProductPropertisQustions = string.Empty });
            pcList = pcList.OrderBy(c => c.Id).ToList();
            ViewBag.ProductCategories = new SelectList(pcList, "Id", "Title");
            var productCategory = await _context.ProductCategories.FindAsync(id);
            ProductCategoryViewModel model = new ProductCategoryViewModel
            {
                Id = productCategory.Id,
                Title = productCategory.Title,
                ProductPropertisQustions = productCategory.ProductPropertisQustions,
                CreatedDate = productCategory.CreatedDate,
                LastUpdateDate = productCategory.LastUpdateDate,
                ParentCategoryId = productCategory.ParentCategoryId
            };
            if (productCategory == null)
            {
                return NotFound();
            }
            return View(model);
        }

        [Route("[action]")]
        // POST: Admin/ProductCategories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Title,ParentCategoryId,ProductPropertisQustions,Id")] ProductCategoryViewModel productCategoryViewModel)
        {
            if (id != productCategoryViewModel.Id && !ProductCategoryExists(productCategoryViewModel.Id))
            {
                return NotFound();
            }
            var model = _context.ProductCategories.Find(productCategoryViewModel.Id);
            model.Title = productCategoryViewModel.Title;
            model.ProductPropertisQustions = productCategoryViewModel.ProductPropertisQustions;
            model.ParentCategoryId = productCategoryViewModel.ParentCategoryId;
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductCategoryExists(model.Id))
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
            var pcList = _context.ProductCategories.ToList();
            pcList.Add(new ProductCategory { Id = 0, Title = "دسته بندی ریشه", ProductPropertisQustions = string.Empty });
            pcList = pcList.OrderBy(c => c.Id).ToList();
            ViewBag.ProductCategories = new SelectList(pcList, "Id", "Title");
            return View(productCategoryViewModel);
        }

        [Route("[action]")]
        // GET: Admin/ProductCategories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(m => m.Id == id);
            if (productCategory == null)
            {
                return NotFound();
            }
            ProductCategoryViewModel model = new ProductCategoryViewModel
            {
                Id = productCategory.Id,
                Title = productCategory.Title,
                ProductPropertisQustions = productCategory.ProductPropertisQustions,
                CreatedDate = productCategory.CreatedDate,
                LastUpdateDate = productCategory.LastUpdateDate,
                ParentCategoryId = productCategory.ParentCategoryId
            };
            return View(model);
        }

        [Route("[action]")]
        // POST: Admin/ProductCategories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productCategory = await _context.ProductCategories.FindAsync(id);
            if (productCategory != null)
            {
                _context.ProductCategories.Remove(productCategory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductCategoryExists(int id)
        {
            return _context.ProductCategories.Any(e => e.Id == id);
        }
    }
}
