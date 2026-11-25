using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Core.Interfaces
{
    //TourData (sql) uses this in the app, FakeTourData uses it in the tests
    public interface ITourData
    {
        //every row in the Tour table
        Tour[] GetTours();
        //true if the guide exists
        bool GuideExists(int guideId);
        //inserts the tour and gives back the new TourId
        int SaveTour(Tour tour);
        //saves the edited tour, the Status stays as it is
        void UpdateTour(Tour tour);
        //sets the tour's Status to Cancelled
        void CancelTour(int tourId);
        //throws InvalidOperationException("This tour still has bookings or stops")
        void DeleteTour(int tourId);
    }
}