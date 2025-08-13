using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OnlineShops.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public List<Images>Images { get; set; } 
        [ForeignKey("User")]
        public int  UserId {get; set; }
        [JsonIgnore]
        public Users User { get; set; }

        [ForeignKey("Category")]
        public int ? CategoryId { get; set; }
        public Category Category { get; set; }

        [JsonIgnore]
        public ICollection<OrderItem> OrderItems { get; set; }

    }
}
