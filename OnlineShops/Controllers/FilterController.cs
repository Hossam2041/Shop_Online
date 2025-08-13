using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnlineShops.Controllers
{
    public class FilterController : Controller
    {
        private readonly ShopData db;

        public FilterController(ShopData db )
        {
            this.db = db;
        }
        public IActionResult FilterProduct(GetByCategory product)
        {
            var query = db.products.Include(c => c.Category).Include(c => c.Images).ToList();
            if (!string.IsNullOrEmpty(product.Name))
                query = query.Where(c => c.Name.Contains(product.Name)).ToList();
            if (!string.IsNullOrWhiteSpace(product.Description))
                query = query.Where(c => c.Description.Contains(product.Description)).ToList();
            if (product.Price != 0)
                query = query.Where(c => c.Price == product.Price).ToList();
            if(!string.IsNullOrWhiteSpace(product.Color))
                query=query.Where(c=>c. Color == product.Color).ToList();
            if(!string.IsNullOrWhiteSpace(product.Size))
                query=query.Where(c=>c.Size.Contains(product.Size)).ToList();
            var result = query.Select(x => new GetByCategory
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Color = x.Color,
                Size = x.Size,
                Category=x.Category.CategoryName,
                PhotoUrl=x.Images.Select(img=>$"{Request.Scheme}://{Request.Host}/{img.ImageUrl}").ToList()

            }).ToList();

            return View("Filter",result);
        }
    }
}
