using Microsoft.AspNetCore.Mvc;
using PriceList.Data;

namespace PriceList.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]")]
    public class HomeController : Controller
    {
        private readonly DatabaseContext db;
        public HomeController(DatabaseContext db)
        {
            this.db = db;
        }
        [Route("[action]")]
        public IActionResult Index()
        {
            var model = db.Products.ToList();
            return View(model);
        }
    }
}
