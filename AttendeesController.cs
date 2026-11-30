using Microsoft.AspNetCore.Authorization;
using CECWebApp.API.Models;
using CECWebApp.Domain.Entities;
using CECWebApp.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using System.Text.Json;

namespace CECWebApp.API.Controllers
{
    [Route("api/attendees")]
    [Authorize]
    [ApiController]
    public class AttendeesController : ControllerBase
    {
        private readonly IAttendeeRepository _attendeeRepository;
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AttendeesController> _logger;

        public AttendeesController(IAttendeeRepository attendeeRepository, 
            IEventRepository eventRepository, 
            IMapper mapper,
            ILogger<AttendeesController> logger)
        {
            _attendeeRepository = attendeeRepository;
            _eventRepository = eventRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // api/attendees endpoint to display attendees list
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendeeDto>>> GetAttendees(int pageNumber = 1, int itemsPerPage = 10)
        {
            try
            {
                // obtain attendees from database
                var (attendeeEntities, paginationMetadata) =
                    await _attendeeRepository.GetAttendeesAsync(pageNumber, itemsPerPage);

                // provide pagination information to client
                Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(paginationMetadata));

                // use automapper to map attendeeEntities to a list of AttendeeDto
                var results = _mapper.Map<IEnumerable<AttendeeDto>>(attendeeEntities);

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    $"Exception while getting attendees.",
                    ex);

                return StatusCode(
                    500,
                    "A problem happened while handling your request");
            }
        }

        // api/attendees/id to display one attendee
        [HttpGet("{id}", Name = "GetAttendee")]
        public async Task<ActionResult<AttendeeDto>> GetAttendee(int id)
        {
            try
            {
                // find one attendee by Id
                var attendeeToReturn = await _attendeeRepository.GetAttendeeAsync(id);

                // return 404 not found if attendee ID does not exist
                if (attendeeToReturn == null)
                {
                    _logger.LogInformation($"Attendee with attendee id: {id} was not found.");
                    return NotFound();
                }

                // use automapper to map an attendee entity to an AttendeeDto
                var attendeeDto = _mapper.Map<AttendeeDto>(attendeeToReturn);

                // return attendee with 200 OK message
                return Ok(attendeeDto);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    $"Exception while getting attendee with id: {id}.", 
                    ex);

                return StatusCode(
                    500,
                    "A problem happened while handling your request");
            }
        }

        // add new attendee to api/attendees
        [HttpPost]
        public async Task<ActionResult<AttendeeDto>> AddAttendee([FromBody] AttendeeToBeCreatedDto newAttendee)
        {
            try
            {
                // Check if the new event ID exists, as it is a foreign key in the DB and so must refer to an event already listed in the DB
                var eventEntity = await _eventRepository.GetEventAsync(newAttendee.EventId);

                // If new eventID does not exist, return a 400 bad request error
                if (eventEntity == null)
                {
                    _logger.LogInformation($"Event with event id: {newAttendee.EventId} was not found.");
                    return BadRequest("The specified EventId does not exist.");
                }

                // Create new attendee entity
                var attendeeEntity = new Attendee
                {
                    AttendeeName = newAttendee.AttendeeName,
                    Phone = newAttendee.Phone,
                    EventId = newAttendee.EventId
                };

                // Add entity to database
                _attendeeRepository.AddAttendee(attendeeEntity);
                await _attendeeRepository.SaveChangesAsync();

                // use automapper to map attendeeEntity to an AttendeeDto
                var attendeeDto = _mapper.Map<AttendeeDto>(attendeeEntity);

                // Return 201 ok message when attendee is created
                return CreatedAtRoute(
                    "GetAttendee",
                    new { id = attendeeDto.Id },
                    attendeeDto);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    $"Exception while adding a new attendee.",
                    ex);

                return StatusCode(
                    500,
                    "A problem happened while handling your request");
            }
        }

        // Delete a specific attendee
        [HttpDelete("{id}", Name = "DeleteAttendee")]
        public async Task<ActionResult<AttendeeDto>> DeleteAttendee(int id)
        {
            try
            {
                var attendeeEntity = await _attendeeRepository.GetAttendeeAsync(id);

                // return 404 not found if attendee ID does not exist
                if (attendeeEntity == null)
                {
                    _logger.LogInformation($"Attendee with attendee id: {id} was not found.");
                    return NotFound();
                }

                // Remove attendee from attendee list
                _attendeeRepository.DeleteAttendee(attendeeEntity);
                await _attendeeRepository.SaveChangesAsync();

                // Return 200 OK message
                return Ok();
            }
            catch (Exception ex) 
            {
                _logger.LogCritical(
                    $"Exception while deleting attendee with id: {id}.",
                    ex);

                return StatusCode(
                    500,
                    "A problem happened while handling your request");
            }

        }


        // Update an attendee's details
        [HttpPut("{id}", Name = "UpdateAttendee")]
        public async Task<ActionResult<AttendeeDto>> UpdateAttendee(int id, [FromBody] AttendeeToBeCreatedDto updatedAttendee)
        {
            try
            {
                var attendeeEntity = await _attendeeRepository.GetAttendeeAsync(id);

                // Return 404 Error if attendee ID does not exist
                if (attendeeEntity == null)
                {
                    _logger.LogInformation($"Attendee with attendee id: {id} was not found.");
                    return NotFound();
                }

                // Check if the new event ID exists, as it is a foreign key in the DB and so must refer to an event already listed in the DB
                var eventEntity = await _eventRepository.GetEventAsync(updatedAttendee.EventId);

                // If new eventID does not exist, return a 400 bad request error
                if (eventEntity == null)
                {
                    _logger.LogInformation($"Event with event id: {updatedAttendee.EventId} was not found.");
                    return BadRequest("The specified EventId does not exist.");
                }
                // Update attendee with new details
                attendeeEntity.AttendeeName = updatedAttendee.AttendeeName;
                attendeeEntity.Phone = updatedAttendee.Phone;
                attendeeEntity.EventId = updatedAttendee.EventId;
                // Save new attendee details to database
                await _attendeeRepository.SaveChangesAsync();

                // Return 200 OK message
                return Ok();
            } 
            catch (Exception ex)
            {
                _logger.LogCritical(
                    $"Exception while updating attendee with id: {id}.",
                    ex);

                return StatusCode(
                    500,
                    "A problem happened while handling your request");
            }
        }

    }
}
