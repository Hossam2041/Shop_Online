using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineShops.Data;
using OnlineShops.Models;
using System.IO; 

namespace OnlineShops.Controllers
{
    public class AddProductController : Controller
    {
        private readonly ShopData db;

        public AddProductController(ShopData db)
        {
            this.db = db;
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Index(AddProduct product)
        {
            var Categories = db.Categories
                      .Select(c => new SelectListItem
                      {
                          Value = c.CategoryId.ToString(),
                          Text = c.CategoryName,
                      }).ToList();

            var products = new AddProduct
            {
                Categories = Categories
            };

            return View("EnterProduct", products);
        }
        [HttpPost]
        public async Task<IActionResult> SaveProduct(AddProduct product)
        {
            var userIdString = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
                return Content("لم يتم العثور على معرف المستخدم.");

            if (!int.TryParse(userIdString, out int userId))
                return Content("معرف المستخدم غير صالح.");

            if (product !=null)
            {
                if (product.CategoryId == null)
                {
                    ModelState.AddModelError("CategoryId", "الفئة مطلوبة");
                    product.Categories = db.Categories
                        .Select(c => new SelectListItem
                        {
                            Value = c.CategoryId.ToString(),
                            Text = c.CategoryName
                        }).ToList();

                    return View("EnterProduct", product);
                }
                var enterdata = new Product()
                {
                    UserId= userId,
                    Name = product.Name,
                    Price = product.Price,
                    Description = product.Description,
                    Size = product.Size,
                    Color = product.Color,
                    CategoryId = product.CategoryId.Value

                };

                db.products.Add(enterdata);
                await db.SaveChangesAsync();

                string UploadFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Upload");
                if (!Directory.Exists(UploadFile))
                    Directory.CreateDirectory(UploadFile);

                foreach (var Photo in product.PhotoUrl)
                {
                    if (Photo != null && Photo.Length > 0)
                    {
                        var extension = Path.GetExtension(Photo.FileName);
                        var FileName = Guid.NewGuid().ToString() + extension;
                        var filePath = Path.Combine(UploadFile, FileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await Photo.CopyToAsync(stream);
                        }

                        var image = new Images
                        {
                            ImageUrl = "/Upload/" + FileName,
                            ProductId = enterdata.Id,
                        };
                        db.images.Add(image);
                    }
                }

                await db.SaveChangesAsync(); 
                return RedirectToAction("Index", "AddProduct");
            }


            var errors = ModelState.Values
              .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();
            string errorMessage = "❌ فشل في تسجيل المنتج:\n" + string.Join("\n", errors);
            return Content(errorMessage);
        }

    }
}
