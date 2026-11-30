using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CECWebApp.Domain.Entities;
using CECWebApp.Domain.Interfaces;
using CECWebApp.Infrastructure.Data;


namespace CECWebApp.Infrastructure.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly CECWebAppDBContext _context;
        public EventRepository(CECWebAppDBContext context)
        {
            _context = context;
        }

        // GET method for /events with async programming
        public async Task<IEnumerable<Event>> GetEventsAsync()
        {
            return await _context.Events.ToListAsync();
        }

        // GET method for /event/{id} with async programming
        public async Task<Event?> GetEventAsync(int eventId)
        {
            return await _context.Events
                .FirstOrDefaultAsync(e => e.Id == eventId);
        }

        // POST method for /event
        public void CreateEvent(Event eventEntity)
        {
            _context.Events.Add(eventEntity);
        }

        // DELETE method for /event
        public void DeleteEvent(Event eventEntity)
        {
            _context.Events.Remove(eventEntity);
        }

        // Save changes to database with async programming
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() >= 0;
        }

        // GET method for /event with pagination
        public async Task<(IEnumerable<Event>, PaginationMetadata)> GetEventsAsync(int pageNumber, int itemsPerPage)
        {
            // obtain list of events from database
            var collection = _context.Events as IQueryable<Event>;

            // count total number of items in the list of events
            var totalItemCount = await collection.CountAsync();

            // pagination metadata
            var paginationMetadata = new PaginationMetadata(totalItemCount, itemsPerPage, pageNumber);
            
            // list of events from page 1
            var collectionToReturn = await collection.Skip(itemsPerPage * (pageNumber - 1)).Take(itemsPerPage).ToListAsync();
            
            // return list of events with pagination metadata
            return (collectionToReturn, paginationMetadata);
        }

        // GET method for the total number of events
        public async Task<int> GetEventCountAsync()
        {
            return await _context.Events.CountAsync();
        }
    }
}
