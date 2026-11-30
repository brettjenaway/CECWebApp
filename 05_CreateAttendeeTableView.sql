-- use the CECWebAppDB database
USE CECWebAppDB;

-- create a view to display all data in the Attendees table
SELECT TOP (1000) [Id], [AttendeeName], [Phone], [EventId]
FROM [CECWebAppDB].[dbo].[Attendees];