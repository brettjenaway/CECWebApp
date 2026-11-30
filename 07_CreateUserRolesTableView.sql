-- use the CECWebAppDB database
USE CECWebAppDB;

-- create a view to display all data in UserRoles table
SELECT TOP (1000) [UserRoleId], [UserRoleName]
FROM [CECWebAppDB].[dbo].[UserRoles];