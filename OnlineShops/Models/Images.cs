using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineShops.Models
{
    public class Images
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
