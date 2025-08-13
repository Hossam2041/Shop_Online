using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace OnlineShops.Controllers
{
    public class GetDataController : Controller
    {
        private readonly ShopData db;

        public GetDataController(ShopData db )
        {
            this.db = db;
        }
        [HttpGet]
        public IActionResult CategoryMen(string Category)
        {
            if (string.IsNullOrEmpty(Category))
            {
                Category = "men";
            }
            
            var products = db.products
                .Include(p => p.Category)
                .Include(p => p.Images)
                   .Where(p => p.Category != null &&
                    p.Category.CategoryName.ToLower() == Category.ToLower())
                .ToList();
           
            var showProduct = products.Select(x => new GetByCategory
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                Description = x.Description,
                Category = x.Category.CategoryName,
                Color = x.Color,
                Size = x.Size,
                
                PhotoUrl = x.Images.Select(img => $"{Request.Scheme}://{Request.Host}/{img.ImageUrl}").ToList()
            }).ToList();


            return View("CategorMen", showProduct);
        }
    }
}
