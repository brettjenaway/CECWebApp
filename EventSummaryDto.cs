namespace CECWebApp.API.Models
{
    public class EventSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int AttendeeCount { get; set; }
    }
}
