using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MuseumTourManagement.Core.Models
{
    public class Guide
    {
        public int GuideId { get; set; }
        public string GuideName { get; set; } = "";
        public string GuideLanguages { get; set; } = "";
        public string Phone { get; set; } = "";
    }
}