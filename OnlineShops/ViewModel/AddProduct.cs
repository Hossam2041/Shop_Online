using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineShops.ViewModel
{
    public class AddProduct
    {
       
        [Required]
        
        public int ? CategoryId { get; set; }
        [NotMapped]
        public List<SelectListItem> Categories { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public List <IFormFile> PhotoUrl { get; set; }
    }
}
