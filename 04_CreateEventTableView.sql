-- use the CECWebAppDB database
USE CECWebAppDB;

-- create a view to display all data in Events table
SELECT TOP (1000) [Id], [Title], [EventLocation], [EventDate]
FROM [CECWebAppDB].[dbo].[Events];