using System.ComponentModel.DataAnnotations;

namespace Final_Project.ViewModels.Admin.Genre
{
    public class GenreEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[a-zA-ZğüşöçıİĞÜŞÖÇ\s]+$", ErrorMessage = "Genre can contain only letters and spaces, digits and symbols are not allowed.")]
        public string Name { get; set; }
    }
}
