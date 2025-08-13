using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShops.Models;
using System.Linq;

namespace OnlineShops.Controllers
{
    public class UserProfilController : Controller
    {
        private readonly ShopData db;

        public UserProfilController(ShopData db)
        {
            this.db = db;
        }

        public IActionResult ShowProfil()
        {
            var userClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userClaim))
                return NotFound("يجب عليك تسجيل الدخول أولاً");

            var userId = int.Parse(userClaim);

            var userProf = db.users
                .Include(c => c.orders)
                    .ThenInclude(o => o.OrderItems) 
                        .ThenInclude(oi => oi.Product)
                         .ThenInclude(p => p.Images)
                .FirstOrDefault(c => c.Id == userId);

            if (userProf == null)
                return BadRequest("لم يتم العثور على المستخدم");

            if (!string.IsNullOrEmpty(userProf.UserName))
            {
                var profil = new UserProfilViewModel
                {
                    UserName = userProf.UserName,
                    Email = userProf.Email,
                    UserPhone = userProf.PhoneNumber,
                    orders = userProf.orders.Select(o => new AddOrder
                    {
                        OrderId = o.Id,
                        FirstName = o.FirstName,
                        LastName = o.LastName,
                        Address = o.Address,
                        City = o.City,
                        Government = o.Government,
                        Quantity = o.Quantity,
                        Products = o.OrderItems.Select(oi => new ProductViewModel
                        {
                                Id = oi.Product.Id,
                                Name = oi.Product.Name,
                                Price = oi.Product.Price,
                               Description = oi.Product.Description,
                               Color = oi.Product.Color,
                               Size = oi.Product.Size,
                            PhotoUrl = $"{Request.Scheme}://{Request.Host}/{oi.Product.Images.FirstOrDefault()?.ImageUrl}"
                              
                        }).ToList()
                    }).ToList()
                };

                return View("Profil", profil);
            }

            return Content("لا يوجد حساب لك، يجب عليك تسجيل الدخول أولاً");
        }

        [HttpPost]
        public IActionResult DeleteOrder(int id)
        {
            var order = db.orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == id);

            if (order != null)
            {
                db.orderItems.RemoveRange(order.OrderItems);
                db.orders.Remove(order);
                db.SaveChanges();
            }

            return RedirectToAction("ShowProfil");
        }

    }
}
