using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnlineShops.Controllers
{
    public class DeleteController : Controller
    {
        private readonly ShopData db;

        public DeleteController(ShopData db)
        {
            this.db = db;
        }
        
        public IActionResult DeleteItem(int id)
        {
            var product = db.products.Include(c => c.Images).FirstOrDefault(c => c.Id == id);

            if (product != null && product.Images != null)
            {
                db.images.RemoveRange(product.Images);
                db.products.Remove(product);
                db.SaveChanges();
                return RedirectToAction("CategoryMen", "GetData");
            }
             return View("DeatilsForProduct", "ShowById");
           
        }
    }
}
