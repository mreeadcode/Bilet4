using Bilet4.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Bilet4.Models
{
    public class TeamMember : BaseEntity
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string FullName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Designation { get; set; }

        [Required]
        public string Image { get; set; }
    }
}
