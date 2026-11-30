-- use the CECWebAppDB database
USE CECWebAppDB;

-- add two records into the Events table
INSERT INTO Events (Title, EventLocation, EventDate)
VALUES ('Clearing leaves from gardens', 'Blue Gum Park', '2026-10-18'), ('Watering new seedlings', 'Eastern Rainforest', '2026-11-23');

-- add three records into the Attendees table
INSERT INTO Attendees (AttendeeName, Phone, EventId)
VALUES ('Henry Smith', 98107878, 1), ('Sam Martinez', 98123434, 2), ('Vera Jonesly', 98123250, 1);
