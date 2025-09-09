using System.ComponentModel.DataAnnotations;

namespace Final_Project.ViewModels.Admin.Author
{
    public class AuthorEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "FullName is required.")]
        [RegularExpression(@"^[a-zA-ZğüşöçıİĞÜŞÖÇ\s\.\-']+$", ErrorMessage = "FullName can contain only letters and symbols, digits are not allowed.")]
        public string FullName { get; set; }

        public IFormFile ImgFile { get; set; }  

    }
}
