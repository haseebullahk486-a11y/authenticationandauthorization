using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace authenticationandauthorization.Models
{
    public class User:IdentityUser
    {
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string Address { get; set; }
    }
}
