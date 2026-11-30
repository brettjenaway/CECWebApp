using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CECWebApp.Domain.Entities;

namespace CECWebApp.Domain.Interfaces
{
    public interface IAttendeeRepository
    {
        // GET Method for /attendees
        Task<IEnumerable<Attendee>> GetAttendeesAsync();

        // GET Method for /attendees/{id}
        Task<Attendee?> GetAttendeeAsync(int attendeeId);

        // POST Method for /attendees
        void AddAttendee(Attendee attendee);

        // DELETE Method for /attendees
        void DeleteAttendee(Attendee attendee);

        // Save changes to database
        Task<bool> SaveChangesAsync();

        // GET all attendees at one event
        Task<IEnumerable<Attendee>> GetAttendeesByEventIdAsync(int eventId);

        // DELETE all attendees in a list
        // Used for the DELETE /event/id method
        void DeleteAttendees(IEnumerable<Attendee> attendees);

        // GET method for GetAttendees with pagination functionality
        Task<(IEnumerable<Attendee>, PaginationMetadata)> GetAttendeesAsync(int pageNumber, int itemsPerPage);
    }
}
