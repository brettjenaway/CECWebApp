using AutoMapper;
using CECWebApp.API.Controllers;
using CECWebApp.API.Models;
using CECWebApp.API.Profiles;
using CECWebApp.Domain;
using CECWebApp.Domain.Entities;
using CECWebApp.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CECWebApp.Tests
{
    public class EventControllerTests
    {
        // Test 1: Check that GET by ID returns 200 OK when the event exists
        [Fact]
        public async Task GetEvent_ReturnsOkObjectResultWhenEventExists()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return a test event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync(new Event
                {
                    Id = 1,
                    Title = "Test Event",
                    EventLocation = "Test Location",
                    EventDate = new DateTime(2026, 8, 11)
                });

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object, 
                attendeeRepositoryMock.Object,
                mapper, 
                loggerMock.Object);

            // Act: call the GetEvent method
            var result = await eventsController.GetEvent(1);

            // Assert: check that the result is 200 OK
            var actionResult = Assert.IsType<ActionResult<EventDto>>(result);
            Assert.IsType<OkObjectResult>(actionResult.Result);
        }

        // Test 2: Check that GET by ID returns 404 Not Found when the event does not exist
        [Fact]
        public async Task GetEvent_ReturnsNotFoundWhenEventDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return no event
            eventRepositoryMock
                .Setup(a => a.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync((Event?)null);

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller
            var eventsController = new EventsController(
                eventRepositoryMock.Object, 
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act
            var result = await eventsController.GetEvent(999);

            // Assert: check that the result is 404 Not Found
            var actionResult = Assert.IsType<ActionResult<EventDto>>(result);
            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        // Test 3: Check that POST event returns 201 Created
        [Fact]
        public async Task CreateEvent_ReturnsCreatedAtRoute()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up SaveChanges to succeed
            eventRepositoryMock
                .Setup(e => e.SaveChangesAsync())
                .ReturnsAsync(true);

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object, 
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create a new event for the test
            var newEvent = new EventToBeCreatedDto
            {
                Title = "Test Event",
                EventLocation = "Test Location",
                EventDate = new DateTime(2026, 8, 11)
            };

            // Act
            var result = await eventsController.CreateEvent(newEvent);

            // Assert: check that the result is 201 Created At Route
            Assert.IsType<CreatedAtRouteResult>(result.Result);
        }

        // Test 4: Check that DELETE event returns 200 OK when the event exists and verify it occurred once
        [Fact]
        public async Task DeleteEvent_ReturnsOkResultWhenEventExists()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up attendee mock repository
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeesByEventIdAsync(It.IsAny<int>()))
                .ReturnsAsync(new List<Attendee>());

            // Set up the event repository to return a test event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync(new Event
                {
                    Id = 1,
                    Title = "Test Event",
                    EventLocation = "Test Location",
                    EventDate = new DateTime(2026, 8, 11)
                });

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object, 
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act: call the DeleteEvent method
            var result = await eventsController.DeleteEvent(1);

            // Assert: check that the result is 200 OK
            Assert.IsType<OkResult>(result);

            // Verify that the event was deleted once
            eventRepositoryMock.Verify(
                e => e.DeleteEvent(It.IsAny<Event>()),
                Times.Once);

            // Verify that the changes were saved once
            eventRepositoryMock.Verify(
                e => e.SaveChangesAsync(),
                Times.Once);
        }

        // Test 5: Check that DELETE event returns 404 Not Found when the event does not exist
        [Fact]
        public async Task DeleteEvent_ReturnsNotFoundWhenEventDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return no event
            eventRepositoryMock
                .Setup(a => a.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync((Event?)null);

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper, 
                loggerMock.Object);

            // Act: call the DeleteEvent method
            var result = await eventsController.DeleteEvent(999);

            // Assert: check that the result is 404 Not Found
            Assert.IsType<NotFoundResult>(result);
        }

        // Test 6: Check that entering an invalid event date (in the past) into EventToBeCreatedDto will return an error
        [Fact]
        public void EventToBeCreatedDto_IsInvalidWhenEventDateIsInThePast()
        {
            // Arrange
            var eventDto = new EventToBeCreatedDto
            {
                Title = "Beach Cleanup",
                EventLocation = "Gold Coast",
                EventDate = DateTime.Today.AddDays(-1)
            };

            var validationContext = new ValidationContext(eventDto);

            // Act
            var validationResults = eventDto.Validate(validationContext).ToList();

            // Assert
            Assert.Contains(
                validationResults,
                v => v.ErrorMessage == "Event date cannot be in the past.");
        }

        // Test 7: Check that entering an invalid event date (in the past) into EventToBeUpdatedDto will return an error
        [Fact]
        public void EventToBeUpdatedDto_IsInvalidWhenEventDateIsInThePast()
        {
            // Arrange - create updated event with a date in the past
            var eventDto = new EventToBeUpdatedDto
            {
                Title = "Beach Cleanup",
                EventLocation = "Gold Coast",
                EventDate = DateTime.Today.AddDays(-1)
            };

            var validationContext = new ValidationContext(eventDto);

            // Act - validate the updated event DTO
            var validationResults =
                eventDto.Validate(validationContext).ToList();

            // Assert - check that the expected validation error is returned
            Assert.Contains(
                validationResults,
                v => v.ErrorMessage == "Event date cannot be in the past.");
        }

        // Test 8: Check that an event title is required
        [Fact]
        public void EventValidation_ReturnsErrorWhenTitleIsMissing()
        {
            // Arrange: create an event DTO with no event title
            var eventDto = new EventToBeCreatedDto
            {
                Title = "",
                EventLocation = "Gold Coast",
                EventDate = DateTime.Today.AddDays(1)
            };

            // Create a collection to store any validation errors
            var validationResults = new List<ValidationResult>();

            // Create a validation context for the event DTO
            var validationContext = new ValidationContext(eventDto);

            // Act: validate the event DTO using its validation attributes
            var isValid = Validator.TryValidateObject(
                eventDto,
                validationContext,
                validationResults,
                true);

            // Assert: check that validation fails
            Assert.False(isValid);

            // Check that the correct validation error message is returned
            Assert.Contains(
                validationResults,
                result => result.ErrorMessage == "Event title is required.");
        }

        // Test 9: Check that an event location is required
        [Fact]
        public void EventValidation_ReturnsErrorWhenLocationIsMissing()
        {
            // Arrange: create an event DTO with no event location
            var eventDto = new EventToBeCreatedDto
            {
                Title = "Beach Cleanup",
                EventLocation = "",
                EventDate = DateTime.Today.AddDays(1)
            };

            // Create a collection to store any validation errors
            var validationResults = new List<ValidationResult>();

            // Create a validation context for the event DTO
            var validationContext = new ValidationContext(eventDto);

            // Act: validate the event DTO using its validation attributes
            var isValid = Validator.TryValidateObject(
                eventDto,
                validationContext,
                validationResults,
                true);

            // Assert: check that validation fails
            Assert.False(isValid);

            // Check that the correct validation error message is returned
            Assert.Contains(
                validationResults,
                result => result.ErrorMessage == "Event location is required.");
        }


        // Test 10: Check that PUT event returns 200 OK when the event exists
        [Fact]
        public async Task UpdateEvent_ReturnsOkResultWhenEventExists()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return an existing event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync(new Event
                {
                    Id = 1,
                    Title = "Old Event",
                    EventLocation = "Old Location",
                    EventDate = new DateTime(2026, 8, 20)
                });

            // Set up SaveChangesAsync to succeed
            eventRepositoryMock
                .Setup(e => e.SaveChangesAsync())
                .ReturnsAsync(true);

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());
            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create updated event details
            var updatedEvent = new EventToBeUpdatedDto
            {
                Title = "Updated Event",
                EventLocation = "Updated Location",
                EventDate = new DateTime(2026, 8, 25)
            };

            // Act: call the UpdateEvent method
            var result = await eventsController.UpdateEvent(1, updatedEvent);

            // Assert: check that the result is 200 OK
            Assert.IsType<OkResult>(result);

            // Verify that the changes were saved once
            eventRepositoryMock.Verify(
                e => e.SaveChangesAsync(),
                Times.Once);
        }

        // Test 11: Check that PUT event returns 404 Not Found when the event does not exist
        [Fact]
        public async Task UpdateEvent_ReturnsNotFoundWhenEventDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return no event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync((Event?)null);

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create updated event details
            var updatedEvent = new EventToBeUpdatedDto
            {
                Title = "Updated Event",
                EventLocation = "Updated Location",
                EventDate = new DateTime(2026, 8, 25)
            };

            // Act: call the UpdateEvent method with an event ID that does not exist
            var result = await eventsController.UpdateEvent(999, updatedEvent);

            // Assert: check that the result is 404 Not Found
            Assert.IsType<NotFoundResult>(result);

            // Verify that changes were not saved
            eventRepositoryMock.Verify(
                e => e.SaveChangesAsync(),
                Times.Never);
        }


        // Test 12: Test additional features - pagination (events)
        //          Check that GET events returns 200 OK with a paginated event list
        [Fact]
        public async Task GetEvents_Pagination_ReturnsOkObjectResultWithEvents()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Create test list of events
            var events = new List<Event>
    {
        new Event
        {
            Id = 1,
            Title = "Event One",
            EventLocation = "Location One",
            EventDate = new DateTime(2026, 8, 25)
        },
        new Event
        {
            Id = 2,
            Title = "Event Two",
            EventLocation = "Location Two",
            EventDate = new DateTime(2026, 8, 26)
        }
    };

            // Create pagination metadata for the test result
            var paginationMetadata = new PaginationMetadata(
                events.Count,
                10,
                1);

            // Set up the event repository to return events and pagination data
            eventRepositoryMock
                .Setup(e => e.GetEventsAsync(1, 10))
                .ReturnsAsync((events, paginationMetadata));

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());
            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create an HTTP context so the controller can add the pagination response header
            eventsController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act: call the GetEvents method
            var result = await eventsController.GetEvents();

            // Assert: check that the result is 200 OK
            var actionResult =
                Assert.IsType<ActionResult<IEnumerable<EventDto>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            // Check that two events are returned
            var returnedEvents =
                Assert.IsAssignableFrom<IEnumerable<EventDto>>(okResult.Value);

            Assert.Equal(2, returnedEvents.Count());
        }

        // Test 13: Test additional features - pagination (events)
        //          Check that GET events uses the requested pagination values
        [Fact]
        public async Task GetEvents_Pagination_UsesRequestedPaginationValues()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Create an empty event list for the test result
            var events = new List<Event>();

            // Create pagination metadata for page 2 with 5 items per page
            var paginationMetadata = new PaginationMetadata(
                0,
                5,
                2);

            // Set up the event repository to return the test result
            eventRepositoryMock
                .Setup(e => e.GetEventsAsync(2, 5))
                .ReturnsAsync((events, paginationMetadata));

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());
            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create an HTTP context so the controller can add the pagination response header
            eventsController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act: call GetEvents with page 2 and 5 items per page
            var result = await eventsController.GetEvents(2, 5);

            // Assert: check that the result is 200 OK
            var actionResult =
                Assert.IsType<ActionResult<IEnumerable<EventDto>>>(result);
            Assert.IsType<OkObjectResult>(actionResult.Result);

            // Verify that the repository received the requested pagination values
            eventRepositoryMock.Verify(
                e => e.GetEventsAsync(2, 5),
                Times.Once);
        }


        // Test 14: Check that GET events returns 200 OK with an empty list when no events exist
        [Fact]
        public async Task GetEvents_ReturnsOkObjectResultWithEmptyList()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Create an empty event list
            var events = new List<Event>();

            // Create pagination metadata for an empty result
            var paginationMetadata = new PaginationMetadata(
                0,
                10,
                1);

            // Set up the event repository to return an empty list
            eventRepositoryMock
                .Setup(e => e.GetEventsAsync(1, 10))
                .ReturnsAsync((events, paginationMetadata));

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create an HTTP context so the controller can add the pagination response header
            eventsController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act: call the GetEvents method
            var result = await eventsController.GetEvents();

            // Assert: check that the result is 200 OK
            var actionResult =
                Assert.IsType<ActionResult<IEnumerable<EventDto>>>(result);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            // Check that an empty event list is returned
            var returnedEvents =
                Assert.IsAssignableFrom<IEnumerable<EventDto>>(okResult.Value);

            Assert.Empty(returnedEvents);
        }


        // Test 15: Check that GET attendees for a specific event returns 200 OK with the attendee list
        [Fact]
        public async Task GetAttendeesByEventId_ReturnsOkObjectResultWithAttendees()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return an existing event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync(new Event
                {
                    Id = 1,
                    Title = "Test Event",
                    EventLocation = "Test Location",
                    EventDate = new DateTime(2026, 8, 25)
                });

            // Create test attendees for the event
            var attendees = new List<Attendee>
    {
        new Attendee
        {
            Id = 1,
            AttendeeName = "Attendee One",
            Phone = "0412345678",
            EventId = 1
        },
        new Attendee
        {
            Id = 2,
            AttendeeName = "Attendee Two",
            Phone = "0498765432",
            EventId = 1
        }
    };

            // Set up the attendee repository to return attendees for the event
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeesByEventIdAsync(1))
                .ReturnsAsync(attendees);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act: call the GetAttendeesByEventId method
            var result = await eventsController.GetAttendeesByEventId(1);

            // Assert: check that the result is 200 OK
            var actionResult =
                Assert.IsType<ActionResult<IEnumerable<AttendeeDto>>>(result);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            // Check that two attendees are returned
            var returnedAttendees =
                Assert.IsAssignableFrom<IEnumerable<AttendeeDto>>(okResult.Value);

            Assert.Equal(2, returnedAttendees.Count());
        }


        // Test 16: Check that GET attendees for a specific event returns 404 Not Found when the event does not exist
        [Fact]
        public async Task GetAttendeesByEventId_ReturnsNotFoundWhenEventDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return no event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync((Event?)null);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act: call the GetAttendeesByEventId method with an event ID that does not exist
            var result = await eventsController.GetAttendeesByEventId(999);

            // Assert: check that the result is 404 Not Found
            var actionResult =
                Assert.IsType<ActionResult<IEnumerable<AttendeeDto>>>(result);

            Assert.IsType<NotFoundResult>(actionResult.Result);

            // Verify that attendees were not retrieved
            attendeeRepositoryMock.Verify(
                a => a.GetAttendeesByEventIdAsync(It.IsAny<int>()),
                Times.Never);
        }

        // Test 17: Check that GET event count returns 200 OK with the total number of events
        [Fact]
        public async Task GetEventCount_ReturnsOkObjectResultWithEventCount()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return a test event count
            eventRepositoryMock
                .Setup(e => e.GetEventCountAsync())
                .ReturnsAsync(5);

            // Configure AutoMapper using the Event profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act: call the GetEventCount method
            var result = await eventsController.GetEventCount();

            // Assert: check that the result is 200 OK
            var actionResult = Assert.IsType<ActionResult<int>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            // Check that the expected event count is returned
            Assert.Equal(5, okResult.Value);

            // Verify that the repository count method was called once
            eventRepositoryMock.Verify(
                e => e.GetEventCountAsync(),
                Times.Once);
        }

        // Test 18: Check that GET event summary returns 200 OK with the correct event details and attendee count
        [Fact]
        public async Task GetEventSummary_ReturnsOkObjectResultWithEventSummary()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<EventsController>>();

            // Set up the event repository to return an existing event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(1))
                .ReturnsAsync(new Event
                {
                    Id = 1,
                    Title = "Test Event",
                    EventLocation = "Test Location",
                    EventDate = new DateTime(2026, 8, 25)
                });

            // Create test attendees for the event
            var attendees = new List<Attendee>
    {
        new Attendee
        {
            Id = 1,
            AttendeeName = "Attendee One",
            Phone = "0412345678",
            EventId = 1
        },
        new Attendee
        {
            Id = 2,
            AttendeeName = "Attendee Two",
            Phone = "0498765432",
            EventId = 1
        }
    };

            // Set up the attendee repository to return attendees for the event
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeesByEventIdAsync(1))
                .ReturnsAsync(attendees);

            // Configure AutoMapper
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<EventProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller
            var eventsController = new EventsController(
                eventRepositoryMock.Object,
                attendeeRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act
            var result = await eventsController.GetEventSummary(1);

            // Assert: check that the result is 200 OK
            var actionResult =
                Assert.IsType<ActionResult<EventSummaryDto>>(result);

            var okResult =
                Assert.IsType<OkObjectResult>(actionResult.Result);

            // Check that the returned summary contains the correct values
            var summary =
                Assert.IsType<EventSummaryDto>(okResult.Value);

            Assert.Equal(1, summary.Id);
            Assert.Equal("Test Event", summary.Title);
            Assert.Equal(2, summary.AttendeeCount);
        }

        
    }
}
