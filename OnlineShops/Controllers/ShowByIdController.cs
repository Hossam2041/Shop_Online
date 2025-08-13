using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnlineShops.Controllers
{
    public class ShowByIdController : Controller
    {
        private readonly ShopData db;

        public ShowByIdController(ShopData db)
        {
            this.db = db;
        }
        public IActionResult DeatilsForProduct(int id)
        {
            var product = db.products
                .Include(c=>c.Category)
                .Include(c=>c.Images)
                .FirstOrDefault(c=>c.Id==id);

            if (product == null)
            {
                return NotFound("المنتج غير موجود");
            }

            var ShowProduct = new GetByCategory
            {
                Id=product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Size = product.Size,
                Color = product.Color,
                Category = product.Category.CategoryName,
                PhotoUrl = product.Images.Select(img => $"{Request.Scheme}://{Request.Host}/{img.ImageUrl}").ToList()
            };
            return View("ShowDetails",ShowProduct);
        }
    }
}
