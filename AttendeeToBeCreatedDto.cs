using System.ComponentModel.DataAnnotations;

namespace CECWebApp.API.Models
{
    public class AttendeeToBeCreatedDto
    {
        [Required(ErrorMessage = "Attendee name is required.")]
        [MaxLength(150, ErrorMessage = "Attendee name cannot exceed 150 characters.")]
        public string AttendeeName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression("^[0-9+ ]+$", ErrorMessage = "Phone number can only contain numbers, spaces and +.")]
        [MinLength(8, ErrorMessage = "Attendee phone number must be at least 8 characters.")]
        [MaxLength(15, ErrorMessage = "Attendee phone number cannot exceed 15 characters.")]
        public string Phone { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "A valid event ID is required.")]
        public int EventId { get; set; }
    }
}
