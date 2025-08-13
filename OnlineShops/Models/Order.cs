using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OnlineShops.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get;set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int Quantity { get; set; }
        public DateTime DateTime { get; set; } = DateTime.Now;
        public string Government { get; set; }
        public string Phone { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        [JsonIgnore]
        public Users User { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }

    }
}
