using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnlineShops.Controllers
{
    public class SearchByNameController : Controller
    {
        private readonly ShopData db;

        public SearchByNameController(ShopData db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult Search(string Name)
        {
            var product = db.products
                .Include(c => c.Images)
                .Include(c => c.Category)
                .Where(c => c.Name == Name);
            var search = product.Select(x => new ShowByName
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Color = x.Color,
                Size = x.Size,
                Category = x.Category.CategoryName,
                PhotoUrl = x.Images.Select(img => $"{Request.Scheme}://{Request.Host}/{img.ImageUrl}").ToList()

            }).ToList();
            return View("Search",search);
        }
    }
}
