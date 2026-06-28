using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceList.Data;
using PriceList.Data.Entities;
using PriceList.Models;

namespace PriceList.Controllers
{
    public class HomeController : Controller
    {
        private readonly DatabaseContext db;
        public HomeController(DatabaseContext db)
        {
            this.db = db;
        }
        public async Task<IActionResult> Index()
        {
            var model = await db.ProductCategories.Where(c=>c.ParentCategoryId == 0).ToListAsync();
            return View(model);
        }
        [Route("products")]
        public async Task<IActionResult> Products(int id)
        {
            IEnumerable<Product> model =  db.Products.Include(c => c.ProductCategories);
            var cat = db.ProductCategories.Find(id);
            ViewBag.Title = cat.Title;
            ViewBag.ChildCategories = db.ProductCategories.Where(c => c.ParentCategoryId == id).ToList();
            ViewBag.ProductPropertisQustions = cat.ProductPropertisQustions.Split(',');
            model = model.Where(c => c.ProductCategories.Any(c => c.Id == id)).ToList();
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
