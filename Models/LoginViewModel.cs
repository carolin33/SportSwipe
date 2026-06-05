using System.ComponentModel.DataAnnotations;

namespace SportSwipe.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Podanie loginu jest wymagane.")]
        public string Username { get; set; }

        [Required(ErrorMessage ="Podanie hasła jest wymagane.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
