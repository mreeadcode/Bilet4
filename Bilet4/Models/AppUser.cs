using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Bilet4.Models
{
    public class AppUser : IdentityRole
    {
        [Required]
        public string UserNameOrEmail { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
