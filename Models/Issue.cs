using MunicipalReporterApp.DataStructures;
using System;

namespace MunicipalReporterApp.Models
{
    public class Issue
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public string Title { get; set; } = "No Title";
        public string Description { get; set; }
        public string Category { get; set; }
        public string Location { get; set; }

        // Use custom MyList instead of List<string>
        public MyList<string> Attachments { get; set; } = new MyList<string>();

        public string Status { get; set; } = "Pending";

        public DateTime ReportDate { get; set; } = DateTime.Now;

        // Return first attachment path for viewing
        public string ImagePath
        {
            get
            {
                return (Attachments != null && Attachments.Count > 0) ? Attachments[0] : null;
            }
        }

        public override string ToString()
        {
            return $"{SubmittedAt:yyyy-MM-dd HH:mm} | {Category} @ {Location} | {Description?.Trim()}";
        }
    }
}
