# Museum Tour Management

CST2550 Group Coursework.

A Windows Forms program in C# for a Leonardo da Vinci museum. Visitors can find and book guided tours, and staff can manage the tours. The data is saved in a SQL Server database. The tours are kept in our own hash table and sorted with our own merge sort.

## What you need

- Windows 10 or 11
- Visual Studio 2026 with the **.NET desktop development** workload (it includes the .NET 10 SDK)
- **SQL Server Express LocalDB**. If it is missing, open the Visual Studio Installer, click Modify, then Individual components, and tick it
- Internet for the first build, because Visual Studio downloads the packages

## 1. Get the code

On GitHub click **Code**, then **Download ZIP**, and extract it. You can also clone the repository with git.

## 2. Create the database

One file makes the whole database: [sql/museum_database.sql](sql/museum_database.sql). It creates the tables, the stored procedures and the sample data.

The sample data rows were made with AI help, based on our Da Vinci research, and checked by the team.

1. Open Visual Studio and click **View**, then **SQL Server Object Explorer**.
2. Open **SQL Server**, right-click **(localdb)\MSSQLLocalDB** and click **New Query**.
3. Copy everything from `sql/museum_database.sql` into the query window.
4. Click **Execute** (the green arrow) and wait for it to finish. Run it only once.

To check it, run this. It should show 7, 42 and 14.

```sql
USE Museum_Tour_Management;
SELECT (SELECT COUNT(*) FROM Tour) AS Tours,
       (SELECT COUNT(*) FROM Exhibit) AS Exhibits,
       (SELECT COUNT(*) FROM Booking) AS Bookings;
```

To start again, delete the database `Museum_Tour_Management` and run the whole file again.

If you use another SQL Server, change `Data Source` in `src/MuseumTourManagement/App.config` to your server name.

## 3. Compile and run

1. Open `src/MuseumTourManagement.slnx` in Visual Studio.
2. In Solution Explorer, right-click the **MuseumTourManagement** project and click **Set as Startup Project**.
3. Press **F5**. The main menu opens.

Or use a terminal in the main folder:

```
dotnet run --project src/MuseumTourManagement
```

## 4. Turn on the AI assistant (optional)

The program works without this step. The assistant just shows "Assistant not available."

1. Get a Gemini API key from [Google AI Studio](https://aistudio.google.com/apikey).
2. Open PowerShell and run this with your own key:

```
setx GEMINI_API_KEY "your-key-here"
```

3. Close Visual Studio and open it again, so it can see the key.

Never put the key in the code or in the repository.

## 5. How to use the program

The main menu has a button for each part.

### Browse Tours

- Choose a day, theme, language, highest price or step-free only, then click **Search**. **Clear** shows every upcoming tour again.
- Click a tour to see its route, stop by stop.
- Click **Book this tour** to book the selected tour.
- Type a question under **Questions? Ask our virtual assistant** and click **Ask**, for example "Which tours are in French?". The assistant can find tours, show their details and work out prices. It cannot book or cancel.

### Book a tour

1. Choose a tour. The form shows the places left and the price of each ticket.
2. Enter the name, the email and the number of tickets.
3. Click **Confirm booking** and write down the booking ID.

A child pays 50% of the adult price, a student 80% and a senior 70%.

### Manage bookings

- Type a booking ID and click **Find**. You can try booking 5 from the sample data.
- Click **Cancel booking** to cancel it. Its places go back to the tour.
- A booking cannot be cancelled in the last 24 hours before the tour.

### Admin (staff)

Type the staff password and click **OK**. It is:

```
MonaLisa_Winked@2Tourists
```

It is written here so that the program can be marked. The code only has the SHA-256 hash of it.

- **Add:** fill in the boxes and click **Add**. If a tour is selected, click **Clear** first.
- **Update:** click a tour in the list, change the boxes and click **Update**.
- **Cancel tour:** the tour stays in the list as Cancelled and visitors cannot book it.
- **Remove:** deletes the tour. It only works if the tour has no bookings and no stops.

## 6. Run the unit tests

In Visual Studio click **Test**, then **Run All Tests**. Or use a terminal in the main folder:

```
dotnet test src/MuseumTourManagement.slnx
```

There are 185 test cases. They do not need the database or the API key.

## If something goes wrong

| Problem | What to do |
|---|---|
| "Could not load the tours from the database" | Do step 2 and check that `App.config` has the right server name |
| "Database 'Museum_Tour_Management' already exists" | The file was already run. Use the database as it is, or delete it and run the file again |
| "Assistant not available." | The API key is missing. Do step 4 and open Visual Studio again |
| "Assistant not available right now." | Check the internet and that the key is correct, then try again |
| The packages are missing | Connect to the internet, right-click the solution and click **Restore NuGet Packages** |

## Folders

| Folder | What is in it |
|---|---|
| `src/MuseumTourManagement` | The program: forms, database classes and the AI assistant |
| `src/MuseumTourManagement.Core` | The hash table, merge sort, TourManager and the functions the assistant uses |
| `src/MuseumTourManagement.Tests` | The unit tests |
| `sql` | The database file |
| `docs` | Plans, minutes, stand-ups, research and pseudocode |
| `report` | The report |
| `media` | Pictures and other media |

## Packages used

- Microsoft.Data.SqlClient: connects to SQL Server
- System.Configuration.ConfigurationManager: reads `App.config`
- Microsoft.SemanticKernel: connects the AI assistant to Gemini
- MSTest: runs the unit tests
