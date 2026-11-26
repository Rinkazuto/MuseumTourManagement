using System;
using System.Collections.Generic;
using System.Text;

namespace MuseumTourManagement.Core.Models
{
    public class Tour
    {
        public int TourId { get; set; }
        public string Title { get; set; } = "";
        public string Theme { get; set; } = "";
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public string Language { get; set; } = "";
        public bool StepFree { get; set; }
        public int Capacity { get; set; }
        public int BookedCount { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; } = "";
        public int GuideId { get; set; }
        public int PlacesLeft => Capacity - BookedCount;
    }
}
