using System.ComponentModel.DataAnnotations;

namespace Store.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage ="Name is required!")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Password is required!")]
        public string? Password { get; set; }

        private string? returnUrl;

        public string ReturnUrl
        {
            get
            {
                if (returnUrl is null)
                    return "/";
                else
                    return returnUrl;
            }
            set { returnUrl = value; }
        }
    }
}
