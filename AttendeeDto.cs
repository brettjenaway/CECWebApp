namespace CECWebApp.API.Models
{
    public class AttendeeDto
    {
        public int Id { get; set; }       
        public string AttendeeName { get; set; } = string.Empty; // SQL NOT NULL
        public string Phone { get; set; } = string.Empty; 
        public int EventId { get; set; }
    }
}
