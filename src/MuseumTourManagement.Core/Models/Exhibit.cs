using System;
using System.Collections.Generic;
using System.Text;

namespace MuseumTourManagement.Core.Models
{
    public class Exhibit
    {
        public int ExhibitId { get; set; }
        public string ExhibitName { get; set; } = "";
        public string Type { get; set; } = "";
        public string ArtistOrMaker { get; set; } = "";
        public string Period { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Theme { get; set; } = "";
        public string Room { get; set; } = "";
        public string Description { get; set; } = "";
        public bool OnDisplay { get; set; }
    }
}
