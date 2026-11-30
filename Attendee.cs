using System;
using System.Collections.Generic;

namespace CECWebApp.Domain.Entities
{
    public partial class Attendee
    {
        public int Id { get; set; }
        public string AttendeeName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public int EventId { get; set; }

        public virtual Event Event { get; set; } = null!;
    }
}
