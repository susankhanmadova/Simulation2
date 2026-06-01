using System.ComponentModel.DataAnnotations;

namespace WebApplication18.ViewModels.Account
{
    public class RegisterVM
    {
        [Required(ErrorMessage ="Name is required")]
        [StringLength(10,ErrorMessage = "must be a maximum of 10 characters")]
        [MinLength(1,ErrorMessage = "must be a minimum of 10 characters")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(10, ErrorMessage = "must be a maximum of 10 characters")]
        [MinLength(1, ErrorMessage = "must be a minimum of 10 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(10, ErrorMessage = "must be a maximum of 10 characters")]
        [MinLength(1, ErrorMessage = "must be a minimum of 10 characters")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage ="email incorrect")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
        [Required(ErrorMessage = "ConfirmPassword is required")]
        [Compare("Password",ErrorMessage ="password don't match")]
        public string ConfirmPassword { get; set; }
    }
}
