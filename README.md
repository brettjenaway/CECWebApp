# CECWebApp

This project is a web application built with C# programming and the ASP.NET Core framework. The primary purpose of the application is to provide a platform for users to create, read, update and delete events and attendees, with data stored in a SQL Server database.

## Required software and tools

- Windows operating system
- Microsoft SQL Server Management Studio (SSMS)
- Visual Studio 2022
- Entity Framework Core (EF Core) tools
- A web browser
- Postman

## Database setup and login instructions

### Part 1: Set up the CECWebAppDB database

1. Open SSMS and connect to the local machine (e.g. localhost).
2. Execute the SQL scripts provided in the DatabaseScripts folder in this order:
	1. 01_CreateCECWebAppDatabase.sql
	2. 02_CreateCECWebAppTables.sql
	3. 03_AddCECWebAppSampleData.sql
	4. 04_CreateEventTableView.sql
	5. 05_CreateAttendeeTableView.sql
	6. 06_AddCECWebAppSampleDataRoles.sql
	7. 07_CreateUserRolesTableView.sql

### Part 2: Create a SQL Server login

1. In SSMS, in the Object Explorer, expand the Security folder, right click on Logins and select New Login.
2. Enter these details:
> Login: CECAdministrator
>
> Password: CecWebApp#123
3. Select 'SQL Server Authentication', enter default password as in Step 2, uncheck 'User must change password at next login', set default database to CECWebAppDB, and click OK.
4. In the Object Explorer, expand these folders Databases > CECWebAppDB > Security, right click Users and select New User.
5. Enter 'CECAdministrator' in User name field and in Login name field.
6. In Owned Schemas page and in Membership page, select these options:
	- db_datareader
	- db_datawriter
	- db_owner
7. Select OK.
8. In the Object Explorer, right click SQL Server name and select Properties. In Security page, select SQL Server and Windows Authentication mode. Click OK and click OK.
9. In the Object Explorer, right click SQL Server name and select Restart. Select OK.
10. In the Object Explorer, select Disconnect.

## How to build and run the web application

1. To start and connect to the database, open SSMS and connect to the SQL Server by selecting SQL Server Authentication and entering the login details above in Part 2 Step 2.
2. Open Visual Studio, select Open a project or solution, navigate to the CECWebApp source code folder, select CECWebApp.sln, and select Open.
3. To build and start the web application, in the top menu, click the green play button. Select Yes, select No, and select OK. Select Yes and select No.
4. The Swagger interface will open in the web browser and note the address in the URL bar.

## How to access the system

### Member user - registration and authentication

1. Open Postman.
2. To first register as a member user, select POST and enter https://localhost:[portnumber]/api/authentication/register into the URL address bar (use the port number indicated in Step 4 when running the application).
3. Select Body and raw JSON. In the request body, enter the registration details as follows:
{ "WebAppUserName": "testUserName2", "WebAppUserFullName": "test UserName2", "UserPassword": "testUserPassword2" }
4. Click Send.
5. To authenticate as a member user, select POST and enter https://localhost:[portnumber]/api/authentication/authenticate into the URL address bar (use the port number as in Step 2).
6. Select Body and raw JSON. In the request body, enter the login details as follows:
{ "userName": "testUserName2", "password": "testUserPassword2" }
7. Click Send and copy the received token in the response body. The token is valid for 1 hour to access the events and attendees data.

### Admin user - registration and authentication

1. Open Postman.
2. To first register as an admin user, select POST and enter https://localhost:[portnumber]/api/authentication/register into the URL address bar (use the port number indicated in Step 4 when running the application).
3. Select Body and raw JSON. In the request body, enter the registration details as follows:
{ "WebAppUserName": "testAdminUser1", "WebAppUserFullName": "test adminUser1", "UserPassword": "testAdminPassword1" }
4. Click Send.
5. To authenticate as an admin user, select POST and enter https://localhost:[portnumber]/api/authentication/authenticate into the URL address bar (use the port number as in Step 2).
6. Select Body and raw JSON. In the request body, enter the login details as follows:
{ "userName": "testAdminUser1", "password": "testAdminPassword1" }
7. Click Send and copy the received token in the response body. The token is valid for 1 hour to access the events and attendees data.

### Access events and attendees data

1. After user authentication, in Postman, select Auth and paste the received token into the Token box.
2. Select the relevant method and API endpoint as seen in the Swagger web page. For example, to get all attendees, select GET and enter https://localhost:[portnumber]/api/events into the URL address bar (use the port number as above). Click Send.

### Log out of application

1. In Postman, in the Auth page, remove the token from the Token box.
2. Close Postman.

### Close application

1. Close the web browser containing the Swagger endpoint information.
2. Close Visual Studio.
3. Close SSMS.