using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioApp.Services.Models
{
    public class RepositoryDetails
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string HtmlUrl { get; set; }
        public int Stars { get; set; }
        public DateTimeOffset LastCommit { get; set; }
        public IReadOnlyList<string> Languages { get; set; }
        public int PullRequestsCount { get; set; }
    }
}
