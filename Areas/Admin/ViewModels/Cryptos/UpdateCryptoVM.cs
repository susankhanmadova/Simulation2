using System.ComponentModel.DataAnnotations;

namespace WebApplication18.Areas.Admin.ViewModels.Cryptos
{
    public class UpdateCryptoVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(10, ErrorMessage = "must be a maximum of 10 characters")]
        [MinLength(1, ErrorMessage = "must be a minimum of 10 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(25, ErrorMessage = "must be a maximum of 10 characters")]
        [MinLength(1, ErrorMessage = "must be a minimum of 10 characters")]
        public string Desc { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
