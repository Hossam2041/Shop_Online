using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShops.Models;

[Authorize(Roles = "Admin")] // يخلي الصفحة للـ Admin بس
public class OrdersController : Controller
{
    private readonly ShopData _db;

    public OrdersController(ShopData db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var orders = _db.orders
            .Include(o => o.User) 
            .Include(o => o.OrderItems) 
            .ToList();

        return View("ShowAllOrders",orders);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var order = _db.orders.FirstOrDefault(o => o.Id == id);
        if (order != null)
        {
            _db.orders.Remove(order);
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}
