using System.ComponentModel.DataAnnotations;

namespace CECWebApp.API.Models
{
    public class EventToBeCreatedDto : IValidatableObject
    {
        [Required(ErrorMessage = "Event title is required.")]
        [MaxLength(200, ErrorMessage = "Event title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event location is required.")]
        [MaxLength(150, ErrorMessage = "Event location cannot exceed 150 characters.")]
        public string EventLocation { get; set; } = string.Empty;
        
        public DateTime EventDate { get; set; }
        // Add validation to ensure event date is not in the past
        public IEnumerable<ValidationResult> Validate(
                ValidationContext validationContext)
        {
            if (EventDate.Date < DateTime.Today)
            {
                yield return new ValidationResult(
                    "Event date cannot be in the past.",
                    new[] { nameof(EventDate) });
            }
        }
}
}
