using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OnlineShops.Models;
using OnlineShops.ViewModel;
using System.Net;

namespace OnlineShops.Controllers
{
    public class CartController : Controller
    {
        private readonly ShopData db;

        public CartController(ShopData db )
        {
            this.db = db;
        }
        public IActionResult AddCart(int id )
        {
            var product = db.products
                .Include(c=>c.Category)
                .Include(c=>c.Images)
                .FirstOrDefault(c=>c.Id==id);
            if (product == null) 
                return NotFound();
            var cart = GetCart();
            var exitingItem=cart.FirstOrDefault(x=>x.ProductId==id);
            if (exitingItem != null)
            {
                exitingItem.Quntity++;
            }
            else
            {
                cart.Add(new CartItems
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Color = product.Color,
                    Quntity = 1,
                    Size = product.Size,
                    Category = product.Category.CategoryName,
                    PhotoUrl = $"{Request.Scheme}://{Request.Host}/{product.Images.FirstOrDefault()?.ImageUrl}"
                });

            }
            SaveCart(cart);
                return RedirectToAction("CategoryMen", "GetData");
        }
        public IActionResult Index()
        {
            var cart = GetCart();
            return View("ShowCart",cart);
        }
        public List<CartItems> GetCart() 
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            return string.IsNullOrEmpty(cartJson)?new List<CartItems>()
               : JsonConvert.DeserializeObject<List<CartItems>>(cartJson);
        }
        private void SaveCart(List<CartItems> cart)
        {
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
        }
        public IActionResult RemoveFormCart(int id )
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c=>c.ProductId==id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
            return RedirectToAction("Index");
        }
        public IActionResult BuyFromCart()
        {
            return View("OrderDane");
        }
        public IActionResult Checkout(Order model)
        {
            var cart = GetCart();
            if (!cart.Any())
                return RedirectToAction("Index");

            var userIdString = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString))
                return RedirectToAction("Login", "Account");

            var userId = int.Parse(userIdString);

            var order = new Order
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Address = model.Address,
                City = model.City,
                Government = model.Government,
                Phone = model.Phone,
                Quantity = cart.Sum(x => x.Quntity),
                DateTime = DateTime.Now,
                UserId = userId,
                OrderItems = cart.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                   
                    Price = c.Price,
                    Quantity = c.Quntity
                }).ToList()
            };

            db.orders.Add(order);
            db.SaveChanges();

            // مسح الكارت بعد عمل الطلب
            SaveCart(new List<CartItems>());

           
            return RedirectToAction("OrderSuccess");
        }

        public IActionResult OrderSuccess()
        {
            return View("Message");
        }

    }
}
