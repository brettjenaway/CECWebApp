using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using CECWebApp.API.Models;
using CECWebApp.Domain.Entities;
using CECWebApp.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Linq.Expressions;

namespace CECWebApp.API.Controllers
{
    [Route("api/events")]
    [Authorize]
    [ApiController]
    public class EventsController : ControllerBase
    {

        private readonly IEventRepository _eventRepository;
        private readonly IAttendeeRepository _attendeeRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<EventsController> _logger;
        public EventsController(IEventRepository eventRepository, IAttendeeRepository attendeeRepository, IMapper mapper, ILogger<EventsController> logger)
        {
            _eventRepository = eventRepository;
            _attendeeRepository = attendeeRepository;
            _mapper = mapper;
            _logger = logger;
        }


        /* access api/events endpoint to display event list with async programming */
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventDto>>> GetEvents(int pageNumber = 1, int itemsPerPage = 10)
        {
            try {
                // obtain events from database
                var (eventEntities, paginationMetadata) = await _eventRepository.GetEventsAsync(pageNumber, itemsPerPage);

                // provide information to client
                Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(paginationMetadata));

                // use automapper to map eventEntities to a list of EventDto
                var results = _mapper.Map<IEnumerable<EventDto>>(eventEntities);

                /* return 200 Ok message */
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while getting events.", ex);
                return StatusCode(500, "A problem happened while handling your request.");
            }
        }


        /* access api/events/id endpoint to display an event with async programming */
        [HttpGet("{id}", Name = "GetEvent")]
        public async Task<ActionResult<EventDto>> GetEvent(int id)
        {
            try {
                // find an event by id
                var eventToBeReturned = await _eventRepository.GetEventAsync(id);

                /* return 404 Not Found message if event is not found */
                if (eventToBeReturned == null)
                {
                    // log error
                    _logger.LogInformation($"Event with event id : {id} was not found.");
                    return NotFound();
                }

                // use automapper to map an eventEntity to an EventDto
                var eventDto = _mapper.Map<EventDto>(eventToBeReturned);

                /* return 200 Ok message */
                return Ok(eventDto);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while getting event with id: {id}.", ex);
                return StatusCode(500, "A problem happened while handling your request.");
            }
        }

        // Display all attendees for a specific event
        [HttpGet("{id}/attendees")]
        public async Task<ActionResult<IEnumerable<AttendeeDto>>> GetAttendeesByEventId(int id)
        {
            try
            {
                // Check that the event exists
                var eventEntity = await _eventRepository.GetEventAsync(id);

                // Log the error if the event ID is not found
                if (eventEntity == null)
                {
                    _logger.LogInformation($"Event with event ID: {id} was not found.");
                    return NotFound();
                }

                // Get all attendees associated with the event
                var attendeeEntities =
                    await _attendeeRepository.GetAttendeesByEventIdAsync(id);

                // Map attendee entities to AttendeeDto objects
                var attendeeDtos =
                    _mapper.Map<IEnumerable<AttendeeDto>>(attendeeEntities);

                // Return 200 Ok with attendee list
                return Ok(attendeeDtos);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    $"Exception while getting attendees for event with ID: {id}.",
                    ex);

                return StatusCode(
                    500,
                    "A problem happened while handling your request.");
            }
        }


        /* access api/events endpoint to add a new event with async programming */
        [HttpPost]
        public async Task<ActionResult<EventDto>> CreateEvent([FromBody] EventToBeCreatedDto eventToCreate)
        {
            try {
                /* create event to be added */
                var eventToAdd = new Event
                {
                    Title = eventToCreate.Title,
                    EventLocation = eventToCreate.EventLocation,
                    EventDate = eventToCreate.EventDate
                };

                /* add event to database */
                _eventRepository.CreateEvent(eventToAdd);
                await _eventRepository.SaveChangesAsync();

                // use automapper to map an eventToAdd to an EventDto
                var eventDto = _mapper.Map<EventDto>(eventToAdd);

                /* return 201 created message and created event in body of response */
                return CreatedAtRoute(
                    "GetEvent",
                    new { id = eventDto.Id },
                    eventDto);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while adding a new event.", ex);
                return StatusCode(500, "A problem happened while handling your request.");
            }
        }



        /* access api/events/id endpoint to remove an event */
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEvent(int id)
        {
            try
            {
                var eventToBeDeleted = await _eventRepository.GetEventAsync(id);

                /* return 404 Not Found message if event is not found */
                if (eventToBeDeleted == null)
                {
                    _logger.LogInformation($"Event with event id : {id} was not found.");
                    return NotFound();
                }

                // Find all attendees registered for this event
                var attendees = await _attendeeRepository.GetAttendeesByEventIdAsync(eventToBeDeleted.Id);

                // Delete all attendees associated with the event
                _attendeeRepository.DeleteAttendees(attendees);

                // Delete the event
                _eventRepository.DeleteEvent(eventToBeDeleted);

                // Save changes to the database
                await _eventRepository.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while deleting event with id: {id}.", ex);
                return StatusCode(500, "A problem happened while handling your request.");
            }
        }


        /* access api/events/id endpoint to update an event with async programming */
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateEvent(
            int id,
            [FromBody] EventToBeUpdatedDto eventToUpdate)
        {
            try {
                var eventToBeUpdated = await _eventRepository.GetEventAsync(id);

                /* return 404 Not Found message if event is not found */
                if (eventToBeUpdated == null)
                {
                    _logger.LogInformation($"Event with event id: {id} was not found.");
                    return NotFound();
                }

                /* update event and return 200 Ok message */
                eventToBeUpdated.Title = eventToUpdate.Title;
                eventToBeUpdated.EventLocation = eventToUpdate.EventLocation;
                eventToBeUpdated.EventDate = eventToUpdate.EventDate;

                await _eventRepository.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while updating event with id: {id}.", ex);
                return StatusCode(500, "A problem happened while handling your request.");
            }
        }


        // Additional Feature
        // Display event summary including total number of attendees
        [HttpGet("{id}/summary")]
        public async Task<ActionResult<EventSummaryDto>> GetEventSummary(int id)
        {
            try
            {
                // Check that the event exists
                var eventEntity = await _eventRepository.GetEventAsync(id);

                if (eventEntity == null)
                {
                    _logger.LogInformation(
                        $"Event with event ID: {id} was not found.");

                    return NotFound();
                }

                // Get all attendees associated with the event
                var attendees =
                    await _attendeeRepository.GetAttendeesByEventIdAsync(id);

                // Create event summary
                var eventSummary = new EventSummaryDto
                {
                    Id = eventEntity.Id,
                    Title = eventEntity.Title,
                    // Count the number of attendees at an event
                    AttendeeCount = attendees.Count() 
                };

                // Return 200 OK with event summary
                return Ok(eventSummary);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    $"Exception while getting summary for event with ID: {id}.",
                    ex);

                return StatusCode(
                    500,
                    "A problem happened while handling your request.");
            }
        }

        //Additional feature
        // Display total number of events
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetEventCount()
        {
            try
            {
                // Get total number of events
                var eventCount = await _eventRepository.GetEventCountAsync();

                // Return 200 OK with total event count
                return Ok(eventCount);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    "Exception while getting total number of events.",
                    ex);

                return StatusCode(
                    500,
                    "A problem happened while handling your request.");
            }
        }

    }
}
