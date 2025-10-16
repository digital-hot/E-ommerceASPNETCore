using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EСommerceASPNETCore.Models
{
    public class AppUser : IdentityUser
    {
        [StringLength(100)]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; } = string.Empty;
    }
}