using MunicipalReporterApp.DataStructures;
using MunicipalReporterApp.Models;

namespace MunicipalReporterApp.Data
{
    public class IssueRepository
    {
        // Use custom list instead of BindingList
        public MyList<Issue> Issues { get; } = new MyList<Issue>();

        // Add new issue
        public void Add(Issue issue)
        {
            if (issue != null)
                Issues.Add(issue);
        }

        // Get total count
        public int Count => Issues.Count;
    }
}
