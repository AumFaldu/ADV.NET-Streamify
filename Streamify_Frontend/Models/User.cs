using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Streamify_Frontend.Models
{
    public class User
    {
        public int UserId { get; set; }
        [Required(ErrorMessage = "Username is required")]
        [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]    
        public string UserName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string? Password { get; set; }
        [Required(ErrorMessage = "Role is required")]
        public string? Role { get; set; }
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
