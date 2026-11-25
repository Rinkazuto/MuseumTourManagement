using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Core.Interfaces
{
    //BookingData (sql) uses this in the app, FakeBookingData uses it in the tests
    public interface IBookingData
    {
        //null if there is no booking with that id
        Booking? GetBooking(int bookingId);
        //also adds booking.TotalPlaces to BookedCount on the Tour row in the database, gives back the new BookingId
        int SaveBooking(Booking booking);
        //also subtracts the booking's places from BookedCount on the Tour row in the database
        void CancelBooking(int bookingId);
    }
}