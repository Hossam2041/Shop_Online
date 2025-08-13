using Microsoft.AspNetCore.Mvc;
using OnlineShops.Models;
using System.Linq;

namespace OnlineShops.Controllers
{
    public class CreateOrderController : Controller
    {
        private readonly ShopData db;

        public CreateOrderController(ShopData db)
        {
            this.db = db;
        }

       
        public IActionResult EnterYourOrder(int productId)
        {
            var order = new AddOrder
            {
                ProductId = productId
            };
            return View("EnterYourOrder", order);
        }

        [HttpPost]
        public IActionResult SaveOrder(AddOrder order)
        {
            

            if (order == null)
                return Content("الطلب غير صالح");

            var userIdString = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
                return Content("لم يتم العثور على معرف المستخدم.");

            if (!int.TryParse(userIdString, out int userId))
                return Content("معرف المستخدم غير صالح.");

            

            

            var productExists = db.products.Any(p => p.Id == order.ProductId);
            if (!productExists)
                return Content("المنتج غير موجود. برجاء اختيار منتج صحيح.");

           
            var newOrder = new Order
            {
                FirstName = order.FirstName,
                LastName = order.LastName,
                Address = order.Address,
                City = order.City,
                UserId = userId, 
                Government = order.Government,
                Phone = order.Phone,
                DateTime = DateTime.Now
            };

            db.orders.Add(newOrder);
            db.SaveChanges();

          
            var orderItem = new OrderItem
            {
                OrderId = newOrder.Id,
                ProductId = order.ProductId,
                Quantity = order.Quantity,
                
            };

            db.orderItems.Add(orderItem);
            db.SaveChanges();

            return View("EnterYourOrder");
        }
    }
}
