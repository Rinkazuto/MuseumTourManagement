USE Museum_Tour_Management;
GO

-- Stored procedures for Museum_Tour_Management

-- Stored procedures for Tour table
-- Stored Procedure GetTours returns every tour (used by TourData.GetTours)
CREATE OR ALTER PROCEDURE GetTours
AS
BEGIN
	SELECT TourId, Title, Theme, StartTime, DurationMinutes, Language, 
		   StepFree, Capacity, BookedCount, Price, Status, GuideId 
	FROM Tour;
END;
GO

-- Stored Procedure GuideExists checks whether GuideId is in the Guide table
-- TourManager uses it before saving a tour so a tour cannot get a guide who does not exist
CREATE OR ALTER PROCEDURE GuideExists
	@GuideId INT
AS
BEGIN
	SELECT CASE WHEN EXISTS(
	SELECT 1 FROM Guide WHERE Guide.GuideId = @GuideId)
	THEN 1 ELSE 0 END AS GuideExists;
END;
GO

-- Stored Procedure SaveTour adds a new tour, then returns the new TourId that SQL Server created
CREATE OR ALTER PROCEDURE SaveTour
	@Title VARCHAR(100),
	@Theme VARCHAR(50),
	@StartTime DATETIME,
	@DurationMinutes INT,
	@Language VARCHAR(30),
	@StepFree BIT,
	@Capacity INT,
	@BookedCount INT,
	@Price DECIMAL(6,2),
	@Status VARCHAR(10),
	@GuideId INT
AS
BEGIN
	INSERT INTO Tour (Title, Theme, StartTime, DurationMinutes, Language, StepFree, Capacity, BookedCount, Price, Status, GuideId)
	VALUES (@Title, @Theme, @StartTime, @DurationMinutes, @Language, @StepFree, @Capacity, @BookedCount, @Price, @Status, @GuideId);

	SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewTourId;
END;
GO

-- Stored Procedure UpdateTour changes an existing tour's details, chosen by its TourId
CREATE OR ALTER PROCEDURE UpdateTour
	@TourId INT,
	@Title VARCHAR(100),
	@Theme VARCHAR(50),
	@StartTime DATETIME,
	@DurationMinutes INT,
	@Language VARCHAR(30),
	@StepFree BIT,
	@Capacity INT,
	@Price DECIMAL(6,2),
	@GuideId INT
AS
BEGIN
	UPDATE Tour
	SET Title = @Title,
		Theme = @Theme,
		StartTime = @StartTime,
		DurationMinutes = @DurationMinutes,
		Language = @Language,
		StepFree = @StepFree,
		Capacity = @Capacity,
		Price = @Price,
		GuideId = @GuideId
	WHERE TourId = @TourId;
END;
GO

-- Stored Procedure DeleteTour removes a tour, chosen by its TourId
CREATE OR ALTER PROCEDURE DeleteTour
	@TourId INT
AS
BEGIN
	DELETE FROM Tour WHERE TourId = @TourId;
END;
GO

-- Stored Procedure CancelTour marks a tour as cancelled (changes only Status)
CREATE OR ALTER PROCEDURE CancelTour
	@TourId INT
AS
BEGIN
	UPDATE Tour SET Status = 'Cancelled' WHERE TourId = @TourId;
END;
GO

-- Stored procedures for Booking table

-- Stored Procedure GetBooking returns a booking by its BookingId
-- TourManager uses it to check whether bookings exist and how many places it had before cancelling
CREATE OR ALTER PROCEDURE GetBooking
	@BookingId INT
AS
BEGIN
	SELECT BookingId, TourId, VisitorName, VisitorEmail, Adults, 
	Children, Students, Seniors, TotalPrice, BookedAt, Status
	FROM Booking
	WHERE BookingId = @BookingId;
END;
GO

-- Stored Procedure SaveBooking saves a booking and adds its places to the tour's BookedCount (in one transaction)
CREATE OR ALTER PROCEDURE SaveBooking
	@TourId INT,
	@VisitorName VARCHAR(100),
	@VisitorEmail VARCHAR(100),
	@Adults INT,
	@Children INT,
	@Students INT,
	@Seniors INT,
	@TotalPrice DECIMAL(7,2),
	@BookedAt DateTime,
	@Status VARCHAR(20)
AS
BEGIN
	SET XACT_ABORT ON; -- if anything fails, undo everything
	BEGIN TRANSACTION;

		-- Save the booking
		INSERT INTO Booking(TourId, VisitorName, VisitorEmail, Adults, Children, Students, Seniors, TotalPrice, BookedAt, Status)
		VALUES(@TourId, @VisitorName, @VisitorEmail, @Adults, @Children, @Students, @Seniors, @TotalPrice, @BookedAt, @Status);

		-- Remember the new ID straight away
		DECLARE @NewBookingId INT = CAST(SCOPE_IDENTITY() AS INT);

		-- Add the places to the tour
		UPDATE Tour
		SET BookedCount = BookedCount + (@Adults + @Children + @Students + @Seniors)
		WHERE TourId = @TourId;

	COMMIT TRANSACTION;

	SELECT @NewBookingId AS NewBookingId;
	
END;
GO

-- Stored Procedure CancelBooking marks a booking as Cancelled and gives its places back to the tour
CREATE OR ALTER PROCEDURE CancelBooking
	@BookingId INT
AS
BEGIN
	SET XACT_ABORT ON;
	BEGIN TRANSACTION;

		-- Look up the booking's tour and places (only if it is still confirmed)
		DECLARE @TourId INT, @Places INT;

		SELECT @TourId = TourId,
			   @Places = Adults + Children + Students + Seniors
		FROM Booking
		WHERE BookingId = @BookingId AND Status = 'Confirmed';

		-- Mark the booking as cancelled
		UPDATE Booking
		SET Status = 'Cancelled'
		WHERE BookingId = @BookingId AND Status = 'Confirmed';

		-- Give the places back to the tour
		UPDATE Tour
		SET BookedCount = BookedCount - @Places
		WHERE TourId = @TourId;

	COMMIT TRANSACTION;
END;
GO