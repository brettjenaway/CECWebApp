using System;
using System.Collections.Generic;

namespace CECWebApp.Domain.Entities
{
    public partial class Event
    {
        public Event()
        {
            Attendees = new HashSet<Attendee>();
        }

        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string EventLocation { get; set; } = null!;
        public DateTime EventDate { get; set; }

        public virtual ICollection<Attendee> Attendees { get; set; }
    }
}
