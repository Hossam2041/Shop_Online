using System.ComponentModel.DataAnnotations;

namespace OnlineShops.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "يجب عليك ادخال اسم المستخدم ")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "يجب عليك ادخال رقم السرى  ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Remeber Me")]
        public bool RemeberMe { get; set; }

    }
}
