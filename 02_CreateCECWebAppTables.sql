-- use the CECWebAppDB database
USE CECWebAppDB;

-- create Events table with columns:
-- 1) Id - integer increases by one (primary key)
-- 2) Title - string (up to 200 characters), indicates event title, not null
-- 3) EventLocation - string (up to 150 characters), indicates event location, not null
-- 4) EventDate - DateTime, indicates event date as YYYY-MM-DDTHH:MM:SS
-- note: Id column has primary key constraint

CREATE TABLE Events (
	Id INT IDENTITY(1,1),
	Title NVARCHAR(200) NOT NULL,
	EventLocation NVARCHAR(150) NOT NULL,
	EventDate DATETIME NOT NULL,
	CONSTRAINT PK_Events_Id PRIMARY KEY (Id)
);

-- create Attendees table with columns:
-- 1) Id - integer increases by one (primary key)
-- 2) AttendeeName - string (up to 150 characters), indicates attendee name, not null
-- 3) Phone - string (up to 15 characters), indicates attendee phone number, not null
-- 4) EventId - integer that references Id column in Events table
-- note: Id column has primary key constraint
-- note: EventId column has foreign key constraint that references Id column in Events table

CREATE TABLE Attendees (
	Id INT IDENTITY(1,1),
	AttendeeName NVARCHAR(150) NOT NULL,
	Phone NVARCHAR(15) NOT NULL,
	EventId INT NOT NULL,
	CONSTRAINT PK_Attendees_Id PRIMARY KEY (Id),
	CONSTRAINT FK_Attendees_EventId FOREIGN KEY (EventId) REFERENCES Events(Id)
);

-- create UserRoles table with columns:
-- 1) UserRoleId - integer increases by one (primary key)
-- 2) UserRoleName - string (up to 150 characters), indicates user role name, not null
-- note: UserRoleId column has primary key constraint

CREATE TABLE UserRoles (
	UserRoleId INT IDENTITY(1,1),
	UserRoleName NVARCHAR(150) NOT NULL,
	CONSTRAINT PK_UserRoles_UserRoleId PRIMARY KEY (UserRoleId),
);

-- create WebAppUsers table with columns:
-- 1) WebAppUserId - integer increases by one (primary key)
-- 2) WebAppUserName - string (up to 150 characters), indicates unique user name of WebAppUser, not null
-- 3) WebAppUserFullName - string (up to 150 characters), indicates full name of WebAppUser, not null
-- 4) UserPasswordHash - string (up to 512 characters), not null
-- 5) UserPasswordSalt - binary, not null
-- 6) WebAppUserRoleId - integer that references UserRoleId column in UserRoles table
-- note: WebAppUserId column has primary key constraint
-- note: WebAppUserName column has unique constraint
-- note: WebAppUserRoleId column has foreign key constraint that references UserRoleId column in UserRoles table

CREATE TABLE WebAppUsers (
	WebAppUserId INT IDENTITY(1,1),
	WebAppUserName NVARCHAR(150) NOT NULL,
	WebAppUserFullName NVARCHAR(150) NOT NULL,
	UserPasswordHash NVARCHAR(512) NOT NULL,
	UserPasswordSalt VARBINARY(MAX) NOT NULL,	
	WebAppUserRoleId INT,
	CONSTRAINT PK_WebAppUsers_WebAppUserId PRIMARY KEY (WebAppUserId),
	CONSTRAINT UQ_WebAppUsers_WebAppUserName UNIQUE ([WebAppUserName]),
	CONSTRAINT FK_WebAppUsers_WebAppUserRoleId FOREIGN KEY (WebAppUserRoleId) REFERENCES UserRoles(UserRoleId)
);