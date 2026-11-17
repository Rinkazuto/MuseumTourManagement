using System;
using System.Collections.Generic;
using System.Text;

namespace MuseumTourManagement.Core.Models
{
    public class TourStop
    {
        public int TourId { get; set; }
        public int ExhibitId { get; set; }
        public int StopOrder { get; set; }
    }
}
