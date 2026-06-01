using System.ComponentModel.DataAnnotations;

namespace WebApplication18.Areas.Admin.ViewModels.Categories
{
    public class UpdateCategoryVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(10, ErrorMessage = "must be a maximum of 10 characters")]
        [MinLength(1, ErrorMessage = "must be a minimum of 10 characters")]
        public string Name { get; set; }
    }
}
