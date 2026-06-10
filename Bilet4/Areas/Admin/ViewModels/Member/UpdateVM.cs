using System.ComponentModel.DataAnnotations;

namespace Bilet4.Areas.Admin.ViewModels.Member
{
    public class UpdateVM
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string FullName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Designation { get; set; }



        public IFormFile? Photo { get; set; }

        public string? Image { get; set; }

    }
}
