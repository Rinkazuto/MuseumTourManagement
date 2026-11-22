using System;
using System.Collections.Generic;
using System.Text;

namespace MuseumTourManagement.Core.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int TourId { get; set; }
        public string VisitorName { get; set; } = "";
        public string VisitorEmail { get; set; } = "";
        public int Adults { get; set; }
        public int Children { get; set; }
        public int Students { get; set; }
        public int Seniors { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime BookedAt { get; set; }
        public string Status { get; set; } = "";
        public int TotalPlaces => Adults + Children + Students + Seniors;

    }
}
