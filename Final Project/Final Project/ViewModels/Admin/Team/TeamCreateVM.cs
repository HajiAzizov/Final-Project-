using System.ComponentModel.DataAnnotations;

namespace Final_Project.ViewModels.Admin.Team
{
    public class TeamCreateVM
    {
        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[a-zA-ZğüşöçıİĞÜŞÖÇ\s\.\-']+$", ErrorMessage = "Name can contain only letters and symbols, digits are not allowed.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Position is required.")]
        [RegularExpression(@"^[a-zA-ZğüşöçıİĞÜŞÖÇ\s\.\-']+$", ErrorMessage = "Position can contain only letters and symbols, digits are not allowed.")]
        public string Position { get; set; }


        [Required]
        public IFormFile Img { get; set; }
    }
}
