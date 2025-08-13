
namespace OnlineShops.ViewModel
{
    public class AddOrder
    {
        public int userId { get; set; }
        public int ProductId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Government { get; set; }
        
        public int Quantity { get; set; }
              
        public string Phone { get; set; }
        public IEnumerable<ProductViewModel> Products { get; internal set; }
        public int OrderId { get; internal set; }
    }
}
