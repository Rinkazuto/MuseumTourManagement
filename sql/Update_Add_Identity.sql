USE Museum_Tour_Management;
GO

-- Removing the existing tables and in reverse order as TourStop and Booking link to Tour
DROP TABLE IF EXISTS TourStop;
DROP TABLE IF EXISTS Booking;
DROP TABLE IF EXISTS Tour;
GO

-- Recreating the tables with IDENTITY on TourId and BookingId
-- Tour: one guided tour at a set date and time
CREATE TABLE Tour(
	TourId INT IDENTITY(1,1) PRIMARY KEY,		-- unique ID for each tour, created automatically (for example:1, 2, 3...)
	Title VARCHAR(100) NOT NULL,
	Theme VARCHAR(50),			-- what the tour is about
	StartTime DATETIME NOT NULL,-- tour date and time
	DurationMinutes INT,		-- how long the tour lasts
	Language VARCHAR(30),		-- language the tour is given in
	StepFree BIT,				-- 1 = wheelchair and buggy friendly route
	Capacity INT,				-- maximum number of people
	BookedCount INT,			-- places already booked
	Price DECIMAL(6,2),				-- adult ticket price
	Status VARCHAR(10),			-- 'Scheduled' or 'Cancelled'
	GuideId INT NOT NULL FOREIGN KEY REFERENCES Guide(GuideId) -- guide who leads it
);

-- Booking: one visitor's booking for a tour
CREATE TABLE Booking(
	BookingId INT IDENTITY(1,1) PRIMARY KEY,		-- unique ID for each booking, created automatically (for example:1, 2, 3...)
	TourId INT NOT NULL FOREIGN KEY REFERENCES Tour(TourId), -- tour being booked
	VisitorName VARCHAR(100) NOT NULL,		
	VisitorEmail VARCHAR(100),		-- for the booking confirmation
	Adults INT,						-- number of adult tickets
	Children INT,					-- number of child tickets
	Students INT,					-- number of student tickets
	Seniors INT,					-- number of senior tickets
	TotalPrice DECIMAL(7,2),	    -- total cost of the booking
	BookedAt DateTime,				-- when the booking was made
	Status VARCHAR(20)				-- 'Confirmed' or 'Cancelled'
);

-- TourStop: link table between Tour and Exhibit (resolves the many-to-many)
CREATE TABLE TourStop(
	TourId INT FOREIGN KEY REFERENCES Tour(TourId),			-- which tour
	ExhibitId INT FOREIGN KEY REFERENCES Exhibit(ExhibitId),-- which exhibit
	StopOrder INT,											-- position on the route: 1, 2, 3...
	PRIMARY KEY(TourId, ExhibitId)							-- composite key: the pair must be unique
);