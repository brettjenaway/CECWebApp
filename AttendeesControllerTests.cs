using AutoMapper;
using CECWebApp.API.Controllers;
using CECWebApp.API.Models;
using CECWebApp.API.Profiles;
using CECWebApp.Domain;
using CECWebApp.Domain.Entities;
using CECWebApp.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CECWebApp.Tests
{
    public class AttendeesControllerTests
    {

        // Test 1: Check that GET by ID returns 200 OK when the attendee exists
        [Fact]
        public async Task GetAttendee_ReturnsOkObjectResultWhenAttendeeExists()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Set up the attendee repository to return a test attendee
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeeAsync(It.IsAny<int>()))
                .ReturnsAsync(new Attendee
                {
                    Id = 1,
                    AttendeeName = "Test Attendee",
                    Phone = "0412345678",
                    EventId = 1
                });

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act: call the GetAttendee method
            var result = await attendeesController.GetAttendee(1);

            // Assert: check that the result is 200 OK
            var actionResult = Assert.IsType<ActionResult<AttendeeDto>>(result);
            Assert.IsType<OkObjectResult>(actionResult.Result);
        }

        // Test 2: Check that GET by ID returns 404 Not Found when the attendee does not exist
        [Fact]
        public async Task GetAttendee_ReturnsNotFoundWhenAttendeeDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Set up the attendee repository to return no attendee
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeeAsync(It.IsAny<int>()))
                .ReturnsAsync((Attendee?)null);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act
            var result = await attendeesController.GetAttendee(999);

            // Assert: check that the result is 404 Not Found
            var actionResult = Assert.IsType<ActionResult<AttendeeDto>>(result);
            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        // Test 3: Check that POST attendee returns 201 Created when the Event ID exists
        [Fact]
        public async Task AddAttendee_ReturnsCreatedAtRouteWhenEventIDExists()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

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

            // Set up SaveChanges to succeed
            attendeeRepositoryMock
                .Setup(a => a.SaveChangesAsync())
                .ReturnsAsync(true);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create a new attendee for the test
            var newAttendee = new AttendeeToBeCreatedDto
            {
                AttendeeName = "Test Attendee",
                Phone = "0412345678",
                EventId = 1
            };

            // Act
            var result = await attendeesController.AddAttendee(newAttendee);

            // Assert: check that the result is 201 Created At Route
            Assert.IsType<CreatedAtRouteResult>(result.Result);
        }

        // Test 4: Check that POST returns 400 Bad Request when the Event ID does not exist
        [Fact]
        public async Task AddAttendee_ReturnsBadRequest_WhenEventDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Set up the event repository to return no event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync((Event?)null);

            // Configure AutoMapper
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create a test attendee DTO with an invalid EventId
            var newAttendee = new AttendeeToBeCreatedDto
            {
                AttendeeName = "Test Attendee",
                Phone = "0412345678",
                EventId = 999
            };

            // Act
            var result = await attendeesController.AddAttendee(newAttendee);

            // Assert: check that the result is 400 Bad Request
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        // Test 5: Check that DELETE attendee returns 200 OK when the attendee exists
        [Fact]
        public async Task DeleteAttendee_ReturnsOkResultWhenAttendeeExists()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Set up the attendee repository to return a test attendee
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeeAsync(It.IsAny<int>()))
                .ReturnsAsync(new Attendee
                {
                    Id = 1,
                    AttendeeName = "Test Attendee",
                    Phone = "0412345678",
                    EventId = 1
                });

            // Set up SaveChangesAsync to succeed
            attendeeRepositoryMock
                .Setup(a => a.SaveChangesAsync())
                .ReturnsAsync(true);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act: call the DeleteAttendee method
            var result = await attendeesController.DeleteAttendee(1);

            // Assert: check that the result is 200 OK
            Assert.IsType<OkResult>(result.Result);

            // Verify that the attendee was deleted once
            attendeeRepositoryMock.Verify(
                e => e.DeleteAttendee(It.IsAny<Attendee>()),
                Times.Once);

            // Verify that the changes were saved once
            attendeeRepositoryMock.Verify(
                e => e.SaveChangesAsync(),
                Times.Once);
        }

        // Test 6: Check that DELETE attendee returns 404 Not Found when the attendee does not exist
        [Fact]
        public async Task DeleteAttendee_ReturnsNotFoundWhenAttendeeDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Set up the attendee repository to return no attendee
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeeAsync(It.IsAny<int>()))
                .ReturnsAsync((Attendee?)null);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Act: call the DeleteAttendee method
            var result = await attendeesController.DeleteAttendee(999);

            // Assert: check that the result is 404 Not Found
            var actionResult = Assert.IsType<ActionResult<AttendeeDto>>(result);
            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        // Test 7: Check that an attendee name is required
        [Fact]
        public void AttendeeValidation_ReturnsErrorWhenNameIsMissing()
        {
            // Arrange: create an attendee DTO with no attendee name
            var attendee = new AttendeeToBeCreatedDto
            {
                AttendeeName = "",
                Phone = "0412345678",
                EventId = 1
            };

            // Create a collection to store any validation errors
            var validationResults = new List<ValidationResult>();

            // Create a validation context for the attendee DTO
            var validationContext = new ValidationContext(attendee);

            // Act: validate the attendee DTO using its validation attributes
            var isValid = Validator.TryValidateObject(
                attendee,
                validationContext,
                validationResults,
                true);

            // Assert: check that validation fails
            Assert.False(isValid);

            // Check that the correct validation error message is returned
            Assert.Contains(
                validationResults,
                result => result.ErrorMessage == "Attendee name is required.");
        }


        // Test 8: Check that validation fails when the phone number contains invalid characters
        [Fact]
        public void AttendeeValidation_ReturnsErrorWhenPhoneIsInvalid()
        {
            // Arrange: create an attendee DTO with an invalid phone number
            var attendee = new AttendeeToBeCreatedDto
            {
                AttendeeName = "Test Attendee",
                Phone = "invalid-phone",
                EventId = 1
            };

            // Create a collection to store any validation errors
            var validationResults = new List<ValidationResult>();

            // Create a validation context for the attendee DTO
            var validationContext = new ValidationContext(attendee);

            // Act: validate the attendee DTO using its validation attributes
            var isValid = Validator.TryValidateObject(
                attendee,
                validationContext,
                validationResults,
                true);

            // Assert: check that validation fails
            Assert.False(isValid);

            // Check that the correct phone validation error message is returned
            Assert.Contains(
                validationResults,
                result => result.ErrorMessage ==
                    "Phone number can only contain numbers, spaces and +.");
        }


        // Test 9: Check that validation fails when the Event ID is invalid
        [Fact]
        public void AttendeeValidation_ReturnsErrorWhenEventIdIsInvalid()
        {
            // Arrange: create an attendee DTO with an invalid Event ID
            var attendee = new AttendeeToBeCreatedDto
            {
                AttendeeName = "Test Attendee",
                Phone = "0412345678",
                EventId = 0
            };

            // Create a collection to store any validation errors
            var validationResults = new List<ValidationResult>();

            // Create a validation context for the attendee DTO
            var validationContext = new ValidationContext(attendee);

            // Act: validate the attendee DTO using its validation attributes
            var isValid = Validator.TryValidateObject(
                attendee,
                validationContext,
                validationResults,
                true);

            // Assert: check that validation fails
            Assert.False(isValid);

            // Check that the correct Event ID validation error message is returned
            Assert.Contains(
                validationResults,
                result => result.ErrorMessage ==
                    "A valid event ID is required.");
        }

        // Test 10: Check that PUT attendee returns 200 OK when the attendee and Event ID exist
        [Fact]
        public async Task UpdateAttendee_ReturnsOkResultWhenAttendeeAndEventExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Set up the attendee repository to return an existing attendee
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeeAsync(It.IsAny<int>()))
                .ReturnsAsync(new Attendee
                {
                    Id = 1,
                    AttendeeName = "Test Name",
                    Phone = "0412345678",
                    EventId = 1
                });

            // Set up the event repository to return an existing event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync(new Event
                {
                    Id = 2,
                    Title = "Test Event",
                    EventLocation = "Test Location",
                    EventDate = new DateTime(2026, 8, 11)
                });

            // Set up SaveChangesAsync to succeed
            attendeeRepositoryMock
                .Setup(a => a.SaveChangesAsync())
                .ReturnsAsync(true);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create updated attendee details
            var updatedAttendee = new AttendeeToBeCreatedDto
            {
                AttendeeName = "Updated Name",
                Phone = "0499999999",
                EventId = 2
            };

            // Act: call the UpdateAttendee method
            var result = await attendeesController.UpdateAttendee(1, updatedAttendee);

            // Assert: check that the result is 200 OK
            Assert.IsType<OkResult>(result.Result);

            // Verify that the changes were saved once
            attendeeRepositoryMock.Verify(
                a => a.SaveChangesAsync(),
                Times.Once);
        }


        // Test 11: Check that PUT attendee returns 404 Not Found when the attendee does not exist
        [Fact]
        public async Task UpdateAttendee_ReturnsNotFoundWhenAttendeeDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Set up the attendee repository to return no attendee
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeeAsync(It.IsAny<int>()))
                .ReturnsAsync((Attendee?)null);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create updated attendee details
            var updatedAttendee = new AttendeeToBeCreatedDto
            {
                AttendeeName = "Updated Name",
                Phone = "0499999999",
                EventId = 2
            };

            // Act: call the UpdateAttendee method with an attendee ID that does not exist
            var result = await attendeesController.UpdateAttendee(999, updatedAttendee);

            // Assert: check that the result is 404 Not Found
            var actionResult = Assert.IsType<ActionResult<AttendeeDto>>(result);
            Assert.IsType<NotFoundResult>(actionResult.Result);

            // Verify that changes were not saved
            attendeeRepositoryMock.Verify(
                a => a.SaveChangesAsync(),
                Times.Never);
        }


        // Test 12: Check that PUT attendee returns 400 Bad Request when the Event ID does not exist
        [Fact]
        public async Task UpdateAttendee_ReturnsBadRequestWhenEventDoesNotExist()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Set up the attendee repository to return an existing attendee
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeeAsync(It.IsAny<int>()))
                .ReturnsAsync(new Attendee
                {
                    Id = 1,
                    AttendeeName = "Old Name",
                    Phone = "0412345678",
                    EventId = 1
                });

            // Set up the event repository to return no event
            eventRepositoryMock
                .Setup(e => e.GetEventAsync(It.IsAny<int>()))
                .ReturnsAsync((Event?)null);

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create updated attendee details with an Event ID that does not exist
            var updatedAttendee = new AttendeeToBeCreatedDto
            {
                AttendeeName = "Updated Name",
                Phone = "0499999999",
                EventId = 999
            };

            // Act: call the UpdateAttendee method
            var result = await attendeesController.UpdateAttendee(1, updatedAttendee);

            // Assert: check that the result is 400 Bad Request
            Assert.IsType<BadRequestObjectResult>(result.Result);

            // Verify that changes were not saved
            attendeeRepositoryMock.Verify(
                a => a.SaveChangesAsync(),
                Times.Never);
        }

        // Test 13: Test additional features - pagination (attendees)
        //          Check that GET attendees returns 200 OK with a paginated attendee list
        [Fact]
        public async Task GetAttendees_Pagination_ReturnsOkObjectResultWithAttendees()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Create test list of attendees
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

            // Create pagination metadata for the test result
            var paginationMetadata = new PaginationMetadata(
                attendees.Count,
                10,
                1);

            // set up the attendee repository to return attendees and pagination data
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeesAsync(1, 10))
                .ReturnsAsync((attendees, paginationMetadata));

            // configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());

            var mapper = new Mapper(mapperConfiguration);

            // create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // create an HTTP context so the controller can add the pagination response header
            // Must be added or test throws an exception error
            attendeesController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act: call the GetAttendees method
            var result = await attendeesController.GetAttendees();

            // Assert: check that the result is 200 OK
            var actionResult = Assert.IsType<ActionResult<IEnumerable<AttendeeDto>>>(result);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            // Check that two attendees are returned
            var returnedAttendees =
                Assert.IsAssignableFrom<IEnumerable<AttendeeDto>>(okResult.Value);

            Assert.Equal(2, returnedAttendees.Count());
        }
 
        // Test 14: Test additional features - pagination (attendees)
        //          Check that GET attendees uses the requested pagination values
        [Fact]
        public async Task GetAttendees_Pagination_UsesRequestedPaginationValues()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Create an empty attendee list for the test result
            var attendees = new List<Attendee>();

            // Create pagination metadata for page 2 with 5 items per page
            var paginationMetadata = new PaginationMetadata(
                0,
                5,
                2);

            // Set up the attendee repository to return the test result
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeesAsync(2, 5))
                .ReturnsAsync((attendees, paginationMetadata));

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());
            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create an HTTP context so the controller can add the pagination response header
            // Must be added or test throws an exception error
            attendeesController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act: call GetAttendees with page 2 and 5 items per page
            var result = await attendeesController.GetAttendees(2, 5);

            // Assert: check that the result is 200 OK
            var actionResult =
                Assert.IsType<ActionResult<IEnumerable<AttendeeDto>>>(result);

            Assert.IsType<OkObjectResult>(actionResult.Result);

            // Verify that the repository received the requested pagination values
            attendeeRepositoryMock.Verify(
                a => a.GetAttendeesAsync(2, 5),
                Times.Once);
        }

        
        // Test 15: Check that GET attendees returns 200 OK with an empty list when no attendees exist
        [Fact]
        public async Task GetAttendees_ReturnsOkObjectResultWithEmptyList()
        {
            // Arrange: create mock repositories
            var attendeeRepositoryMock = new Mock<IAttendeeRepository>();
            var eventRepositoryMock = new Mock<IEventRepository>();
            var loggerMock = new Mock<ILogger<AttendeesController>>();

            // Create an empty attendee list
            var attendees = new List<Attendee>();

            // Create pagination metadata for an empty result
            var paginationMetadata = new PaginationMetadata(
                0,
                10,
                1);

            // Set up the attendee repository to return an empty list
            attendeeRepositoryMock
                .Setup(a => a.GetAttendeesAsync(1, 10))
                .ReturnsAsync((attendees, paginationMetadata));

            // Configure AutoMapper using the Attendee profile
            var mapperConfiguration = new MapperConfiguration(
                cfg => cfg.AddProfile<AttendeeProfile>());
            var mapper = new Mapper(mapperConfiguration);

            // Create the controller using the mock repositories and mapper
            var attendeesController = new AttendeesController(
                attendeeRepositoryMock.Object,
                eventRepositoryMock.Object,
                mapper,
                loggerMock.Object);

            // Create an HTTP context so the controller can add the pagination response header
            attendeesController.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act: call the GetAttendees method
            var result = await attendeesController.GetAttendees();

            // Assert: check that the result is 200 OK
            var actionResult = Assert.IsType<ActionResult<IEnumerable<AttendeeDto>>>(result);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            // Check that an empty attendee list is returned
            var returnedAttendees =
                Assert.IsAssignableFrom<IEnumerable<AttendeeDto>>(okResult.Value);

            Assert.Empty(returnedAttendees);
        }
    }
}