using System.ComponentModel.DataAnnotations;

namespace Final_Project.ViewModels.Admin.Product
{
    public class ProductCreateVM
    {
        [Required]
        public string Name { get; set; }
        [Required(ErrorMessage = "The price cannot be empty.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "There must be a price.")]
        public decimal Price { get; set; }
        [Required]
        public IFormFile ImgFile { get; set; }
        public List<int> AuthorIds { get; set; } = new List<int>();
        public List<int> GenreIds { get; set; } = new();
    }
}
