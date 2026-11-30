using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; 
using CECWebApp.Domain.Entities; 
using CECWebApp.Domain.Interfaces; 
using CECWebApp.Infrastructure.Data; 

namespace CECWebApp.Infrastructure.Repositories
{
    public class AttendeeRepository : IAttendeeRepository
    {
        private readonly CECWebAppDBContext _context;
        public AttendeeRepository(CECWebAppDBContext context)
        {
            _context = context;
        }

        // GET Method for /attendees with asynchronous programming
        public async Task<IEnumerable<Attendee>> GetAttendeesAsync()
        {
            return await _context.Attendees.ToListAsync();
        }

        // GET Method for /attendees/{id} with asynchronous programming
        public async Task<Attendee?> GetAttendeeAsync(int attendeeID)
        {
            return await _context.Attendees.FirstOrDefaultAsync(a => a.Id == attendeeID);
        }

        // POST Method for /attendees
        public void AddAttendee(Attendee attendee)
        {
            _context.Attendees.Add(attendee);
        }

        // DELETE Method for /attendees
        public void DeleteAttendee(Attendee attendee)
        {
            _context.Attendees.Remove(attendee);
        }

        // Save changes to database with asynchronous programming
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() >= 0;
        }

        // GET all attendees at one event with asynchronous programming
        public async Task<IEnumerable<Attendee>> GetAttendeesByEventIdAsync(int eventId)
        {
            return await _context.Attendees
                .Where(a => a.EventId == eventId)
                .ToListAsync();
        }

        // DELETE all attendees in a list
        // Used for the DELETE /event/id method
        public void DeleteAttendees(IEnumerable<Attendee> attendees)
        {
            _context.Attendees.RemoveRange(attendees);
        }


        // GET method for /attendees with pagination with asynchronous programming
        public async Task<(IEnumerable<Attendee>, PaginationMetadata)> GetAttendeesAsync(int pageNumber, int itemsPerPage)
        {
            // get list of attendees from database
            var collection = _context.Attendees as IQueryable<Attendee>;

            // count total number of items in the list of attendees
            var totalItemCount = await collection.CountAsync();

            // pagination metadata
            var paginationMetadata = new PaginationMetadata(totalItemCount, itemsPerPage, pageNumber);

            // obtain requested page of attendees
            var collectionToReturn = await collection
                .Skip(itemsPerPage * (pageNumber - 1))
                .Take(itemsPerPage)
                .ToListAsync();

            // return list of attendees with pagination metadata
            return (collectionToReturn, paginationMetadata);
        }
    }
}
