using CECWebApp.Domain;

/* Display one event in the console */
Event eventOne = new Event(1, "Plant tree seedlings", "Eastern Forest", new DateTime(2026, 9, 18));
Console.WriteLine(eventOne.ReadEventInfo());

/* Display one attendee in the console */
Attendee attendeeOne = new Attendee(1, "Sarah Cole", 98101234);
Console.WriteLine(attendeeOne.ReadAttendeeInfo());

Console.WriteLine("----------");

/* Create event objects */
Event eventTwo = new Event(2, "Remove weeds", "Southern Parkland", new DateTime(2026, 10, 21));
Event eventThree = new Event(3, "Add mulch to planted seedlings", "Eastern Forest", new DateTime(2026, 9, 25));
Event eventFour = new Event(4, "Clear weeds from path", "Blue River Grassland", new DateTime(2026, 11, 24));

/* Create attendee objects */
Attendee attendeeTwo = new Attendee(2, "Erica Grove", 98105678);
Attendee attendeeThree = new Attendee(3, "Chris Northam", 98128094);

/* Create lists of events and attendees */
var eventList = new List<Event>() { eventOne, eventTwo, eventThree, eventFour };
var attendeeList = new List<Attendee> { attendeeOne, attendeeTwo, attendeeThree };

/* Display lists of events and attendees */
Console.WriteLine("List of events:");
foreach (var item in eventList) {
    Console.WriteLine(item.ReadEventInfo());
}

Console.WriteLine("----------");
Console.WriteLine("List of attendees:");

foreach (var item in attendeeList)
{
    Console.WriteLine(item.ReadAttendeeInfo());
}

Console.WriteLine("----------");

/* Display number of events and attendees */
var numEvents = eventList.Count;
var numAttendees = attendeeList.Count;
Console.WriteLine($"Number of events: {numEvents}");
Console.WriteLine($"Number of attendees: {numAttendees}");