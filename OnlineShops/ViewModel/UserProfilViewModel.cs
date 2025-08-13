namespace OnlineShops.ViewModel
{
    public class UserProfilViewModel
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string UserPhone {  get; set; }
        public List<AddOrder> orders { get; set; }=new List<AddOrder>();
        public List<ProductViewModel> Products { get; set; }=new List<ProductViewModel>();

    }
}
