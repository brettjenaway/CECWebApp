using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CECWebApp.Domain.Entities;

namespace CECWebApp.Domain.Interfaces
{
    public interface IEventRepository
    {
        // GET method for /events with async programming
        Task<IEnumerable<Event>> GetEventsAsync();

        // GET method for /event/{id} with async programming
        Task<Event?> GetEventAsync(int eventId);

        // POST method for /event
        void CreateEvent(Event eventEntity);

        // DELETE method for /event
        void DeleteEvent(Event eventEntity);

        // Save changes to database with async programming
        Task<bool> SaveChangesAsync();

        // GET method for /event with pagination
        Task<(IEnumerable<Event>, PaginationMetadata)> GetEventsAsync(int pageNumber, int itemsPerPageSize);
    
        // GET method for total number of events
        Task<int> GetEventCountAsync();
    }
}
