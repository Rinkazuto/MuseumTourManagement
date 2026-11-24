USE Museum_Tour_Management;
GO

-- Stored procedures for Museum_Tour_Management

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