using System.ComponentModel.DataAnnotations;

namespace OnlineShops.ViewModel
{
    public class RegsisterViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
        public string Phone {  get; set; }
    }
}
