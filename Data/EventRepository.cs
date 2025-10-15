using MunicipalReporterApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MunicipalReporterApp.Data
{
    public class EventRepository
    {
        // Store events in a SortedDictionary for organized access
        public SortedDictionary<DateTime, Event> Events { get; } = new SortedDictionary<DateTime, Event>();

        // Track recently viewed events (stack)
        private Stack<Event> recentlyViewed = new Stack<Event>();

        // Track event categories using a HashSet
        public HashSet<string> Categories { get; } = new HashSet<string>();

        // Queue for new submissions (future use)
        private Queue<Event> newEventQueue = new Queue<Event>();

        public EventRepository()
        {
            LoadSampleEvents();
        }

        // Add event
        public void Add(Event ev)
        {
            if (ev == null) return;
            Events[ev.Date] = ev;
            Categories.Add(ev.Category);
            newEventQueue.Enqueue(ev);
        }

        // Get all events
        public List<Event> GetAllEvents() => Events.Values.ToList();

        // Search by category/date
        public List<Event> Search(string category, DateTime? date)
        {
            return Events.Values.Where(ev =>
                (string.IsNullOrEmpty(category) || ev.Category.Equals(category, StringComparison.OrdinalIgnoreCase)) &&
                (!date.HasValue || ev.Date.Date == date.Value.Date)
            ).ToList();
        }

        // Sort by date or category
        public List<Event> Sort(string sortBy)
        {
            switch (sortBy)
            {
                case "Category":
                    return Events.Values.OrderBy(e => e.Category).ToList();
                default:
                    return Events.Values.OrderBy(e => e.Date).ToList();
            }
        }


        // Recommendation: suggest similar category based on last searches
        public List<Event> Recommend(string lastCategory)
        {
            return Events.Values.Where(e => e.Category == lastCategory).Take(3).ToList();
        }

        // Load sample data
        private void LoadSampleEvents()
        {
            var sampleImages = new List<Image>
{
             Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "event1.jpg")),
             Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "event2.jpg")),
             Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "event3.jpg")),
             Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "event4.jpg"))

            };
            var random = new Random();
            var categories = new[] { "Community", "Environment", "Sports", "Education", "Culture" };
            var locations = new[] { "Town Hall", "Main Park", "Library", "Stadium", "Beachfront" };

            for (int i = 0; i < 15; i++)
            {
                var ev = new Event(
                    $"Event #{i + 1}",
                    categories[random.Next(categories.Length)],
                    DateTime.Now.AddDays(random.Next(1, 30)),
                    "Join us for this exciting community event!",
                    locations[random.Next(locations.Length)],
                    sampleImages[random.Next(sampleImages.Count)]
                );
                Add(ev);
            }
        }
    }
}
