using MuseumTourManagement.Core.Interfaces;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Core.DataStructures
{
    //keeps all the tours in the hash table and checks the rules agreed in S2-01
    //always saves to the database first then updates the hash table
    public class TourManager
    {
        //discounts off the adult price (m makes it a decimal)
        public const decimal ChildRate = 0.50m;
        public const decimal StudentRate = 0.80m;
        public const decimal SeniorRate = 0.70m;
        private readonly SimpleHashTable<int, Tour> _tours = new SimpleHashTable<int, Tour>();
        private readonly ITourData _tourData;
        private readonly IBookingData _bookingData;

        //app passes the real data classes, tests pass the fakes
        //methods that need the time take now, the form passes DateTime.Now and tests pass a fixed time
        public TourManager(ITourData tourData, IBookingData bookingData)
        {
            this._tourData = tourData;
            this._bookingData = bookingData;
        }

        //so the tests can check the count and the resizing
        public int TourCount => _tours.Count;
        public int TableCapacity => _tours.Capacity;

        //runs once when the app starts, O(n)
        public void LoadTours()
        {
            Tour[] all = _tourData.GetTours();
            for (int i = 0; i < all.Length; i++)
            {
                _tours.Put(all[i].TourId, all[i]);
            }
        }

        //O(1) on average, throws KeyNotFoundException if the tour is not there
        public Tour GetTour(int tourId)
        {
            return _tours.Get(tourId);
        }

        //every tour including cancelled ones, in time order, O(n log n)
        public Tour[] GetAllTours()
        {
            Tour[] all = _tours.GetAllValues();
            TourSorter.MergeSort(all, 0, all.Length - 1);
            return all;
        }

        //validation agreed in S2-01, the lengths match the SQL columns
        private void CheckTour(Tour t)
        {
            if (string.IsNullOrWhiteSpace(t.Title))
            {
                throw new ArgumentException("Title cannot be blank");
            }
            if (t.Title.Length > 100)
            {
                throw new ArgumentException("Title must be 100 characters or less");
            }
            if (t.Theme != null && t.Theme.Length > 50)
            {
                throw new ArgumentException("Theme must be 50 characters or less");
            }
            if (t.Language != null && t.Language.Length > 30)
            {
                throw new ArgumentException("Language must be 30 characters or less");
            }
            if (t.DurationMinutes < 1)
            {
                throw new ArgumentException("Duration must be more than 0");
            }
            if (t.Price < 0)
            {
                throw new ArgumentException("Price cannot be negative");
            }
            if (t.Price > 9999.99m)
            {
                throw new ArgumentException("Price cannot be more than 9999.99"); //price is Decimal(6,2) in SQL
            }
            if (t.Price * 100 != (long)(t.Price * 100))
            {
                throw new ArgumentException("Price can only have 2 decimal places"); //sql would round it so refuse it
            }
            if (t.Capacity < 1)
            {
                throw new ArgumentException("Capacity must be at least 1");
            }
        }

        public void AddTour(Tour t, DateTime now)
        {
            CheckTour(t);
            if (t.StartTime <= now)
            {
                throw new ArgumentException("A new tour cannot be in the past");
            }
            if (!_tourData.GuideExists(t.GuideId))
            {
                throw new KeyNotFoundException("Guide not found");
            }
            t.BookedCount = 0;
            t.Status = "Scheduled"; //new tours always start as scheduled
            t.TourId = _tourData.SaveTour(t); //database first
            _tours.Put(t.TourId, t); //then the hash table
        }

        //t must be a new Tour object made by the form, not the one GetTour returned,
        //so a refused update never changes the tour already in the hash table
        public void UpdateTour(Tour t, DateTime now)
        {
            Tour old = _tours.Get(t.TourId); //throws if it does not exist
            CheckTour(t);
            if (t.StartTime != old.StartTime && t.StartTime <= now)
            {
                throw new ArgumentException("A tour cannot be moved into the past"); //an old tour can still be edited
            }
            t.BookedCount = old.BookedCount; //the form should never change this
            t.Status = old.Status; //the Status only changes through CancelTour (S2-01)
            if (t.Capacity < t.BookedCount)
            {
                throw new InvalidOperationException("Capacity cannot be below the " + t.BookedCount + " places already booked");
            }
            if (!_tourData.GuideExists(t.GuideId))
            {
                throw new KeyNotFoundException("Guide not found");
            }
            _tourData.UpdateTour(t);
            _tours.Put(t.TourId, t); //Put replaces the old one
        }

        public void CancelTour(int tourId, DateTime now)
        {
            Tour t = _tours.Get(tourId); //throws if it does not exist
            if (t.Status == "Cancelled")
            {
                throw new InvalidOperationException("Tour is already cancelled");
            }
            if (t.StartTime <= now)
            {
                throw new InvalidOperationException("Tour has already started");
            }
            _tourData.CancelTour(tourId); //database first
            t.Status = "Cancelled"; //then the tour in memory
        }

        public void RemoveTour(int tourId)
        {
            _tours.Get(tourId); //throws if it does not exist
            _tourData.DeleteTour(tourId); //throws if it still has bookings or stops
            _tours.Remove(tourId); //only gets here if the delete worked
        }

        //O(n + k log k), goes through every tour then sorts the ones that matched
        public Tour[] FilterTours(DateTime? day, string? theme, string? language, bool stepFreeOnly, decimal? maxPrice, DateTime now)
        {
            Tour[] all = _tours.GetAllValues();
            Tour[] matches = new Tour[all.Length];
            int count = 0;
            for (int i = 0; i < all.Length; i++)
            {
                Tour t = all[i];
                //skip the tour if it fails any filter, null or empty means that filter was not picked
                if (t.Status != "Scheduled")
                {
                    continue; //cancelled tours never show
                }
                if (t.StartTime <= now)
                {
                    continue; //already started
                }
                if (day != null && t.StartTime.Date != day.Value.Date)
                {
                    continue;
                }
                if (!string.IsNullOrEmpty(theme) && t.Theme != theme)
                {
                    continue;
                }
                if (!string.IsNullOrEmpty(language) && t.Language != language)
                {
                    continue;
                }
                if (stepFreeOnly && !t.StepFree)
                {
                    continue;
                }
                if (maxPrice != null && t.Price > maxPrice.Value)
                {
                    continue;
                }
                matches[count] = t; //passed every filter
                count++;
            }
            Tour[] result = TourSorter.CopyFirst(matches, count);
            TourSorter.MergeSort(result, 0, count - 1);
            return result;
        }

        //adult price with the discount for each ticket type, rounded to 2 decimals like the database
        public decimal CalculateTotalPrice(Booking b, decimal tourPrice)
        {
            decimal total = tourPrice * (b.Adults
                    + b.Children * ChildRate
                    + b.Students * StudentRate
                    + b.Seniors * SeniorRate);
            return (decimal)(long)(total * 100 + 0.5m) / 100; //halves round up like SQL Server (5.125 gives 5.13)
        }

        //finds one booking by its ID for ManageBookingsForm, bookings are not in the hash table so it asks the database
        public Booking GetBooking(int bookingId)
        {
            Booking? b = _bookingData.GetBooking(bookingId);
            if (b == null)
            {
                throw new KeyNotFoundException("Booking not found");
            }
            return b;
        }

        public void AddBooking(Booking b, DateTime now)
        {
            Tour t = _tours.Get(b.TourId); //throws if the tour does not exist
            if (string.IsNullOrWhiteSpace(b.VisitorName))
            {
                throw new ArgumentException("Visitor name cannot be blank");
            }
            if (b.VisitorName.Length > 100)
            {
                throw new ArgumentException("Visitor name must be 100 characters or less");
            }
            if (string.IsNullOrWhiteSpace(b.VisitorEmail))
            {
                throw new ArgumentException("Email cannot be blank");
            }
            if (!b.VisitorEmail.Contains('@'))
            {
                throw new ArgumentException("Email must contain an @");
            }
            if (b.VisitorEmail.Length > 100)
            {
                throw new ArgumentException("Email must be 100 characters or less");
            }
            if (b.Adults < 0 || b.Children < 0 || b.Students < 0 || b.Seniors < 0)
            {
                throw new ArgumentException("Ticket numbers cannot be negative");
            }
            if (b.TotalPlaces == 0)
            {
                throw new ArgumentException("Enter at least one ticket");
            }
            if (t.Status != "Scheduled")
            {
                throw new InvalidOperationException("Tour is cancelled");
            }
            if (t.StartTime <= now)
            {
                throw new InvalidOperationException("Tour has already started");
            }
            if (b.TotalPlaces > t.PlacesLeft)
            {
                if (t.PlacesLeft == 1)
                {
                    throw new InvalidOperationException("Only 1 place left");
                }
                throw new InvalidOperationException("Only " + t.PlacesLeft + " places left");
            }
            b.TotalPrice = CalculateTotalPrice(b, t.Price);
            b.BookedAt = now;
            b.Status = "Confirmed";
            b.BookingId = _bookingData.SaveBooking(b); //database first
            t.BookedCount = t.BookedCount + b.TotalPlaces; //keep the tour in memory up to date
        }

        public void CancelBooking(int bookingId, DateTime now)
        {
            Booking? b = _bookingData.GetBooking(bookingId);
            if (b == null)
            {
                throw new KeyNotFoundException("Booking not found");
            }
            if (b.Status == "Cancelled")
            {
                throw new InvalidOperationException("Already cancelled");
            }
            Tour t = _tours.Get(b.TourId);
            //exactly 24 hours is too late as well (survey rule), but a cancelled tour can always be cancelled (S2-01)
            if (t.Status == "Scheduled" && t.StartTime - now <= TimeSpan.FromHours(24))
            {
                throw new InvalidOperationException("Too late to cancel");
            }
            _bookingData.CancelBooking(bookingId); //database first
            t.BookedCount = t.BookedCount - b.TotalPlaces; //give the places back in memory
        }
    }
}