using System.ComponentModel.DataAnnotations;

namespace Final_Project.ViewModels.Admin.Team
{
    public class TeamEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[a-zA-ZğüşöçıİĞÜŞÖÇ\s\.\-']+$", ErrorMessage = "Name can contain only letters and symbols, digits are not allowed.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Position is required.")]
        [RegularExpression(@"^[a-zA-ZğüşöçıİĞÜŞÖÇ\s\.\-']+$", ErrorMessage = "Position can contain only letters and symbols, digits are not allowed.")]
        public string Position { get; set; }

        public IFormFile Img { get; set; }
    }
}
