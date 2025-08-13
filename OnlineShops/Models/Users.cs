using Microsoft.AspNetCore.Identity;

namespace OnlineShops.Models
{
    public class Users:IdentityUser<int>
    {
       
        public List<Product> Products { get; set; }=new List<Product>();
        public List <Order>orders { get; set; }= new List<Order>();

    }
}
