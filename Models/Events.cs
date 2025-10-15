using System;
using System.Drawing;

namespace MunicipalReporterApp.Models
{
    public class Event
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public Image EventImage { get; set; } // Image for each event

        public Event(string title, string category, DateTime date, string description, string location, Image eventImage)
        {
            Title = title;
            Category = category;
            Date = date;
            Description = description;
            Location = location;
            EventImage = eventImage;
        }

        public override string ToString()
        {
            return $"{Title} ({Category}) - {Date:dd MMM yyyy} @ {Location}";
        }
    }
}
