using System.ComponentModel.DataAnnotations;

namespace CECWebApp.API.Models
{
    public class RegisterWebAppUserDto
    {
        [Required(ErrorMessage = "Username is required.")]
        [MaxLength(150, ErrorMessage = "Username cannot exceed 150 characters.")]
        public string WebAppUserName { get; set; } = String.Empty;

        [Required(ErrorMessage = "User full name is required.")]
        [MaxLength(150, ErrorMessage = "User full name cannot exceed 150 characters.")]
        public string WebAppUserFullName { get; set; } = String.Empty;

        [Required(ErrorMessage = "User password is required.")]
        [MinLength(8)]
        public string UserPassword { get; set; } = String.Empty;

    }
}
