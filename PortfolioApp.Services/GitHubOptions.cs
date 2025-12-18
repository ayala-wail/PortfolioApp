using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioApp.Services
{
    public class GitHubOptions
    {
        public const string GitHubSettings = "GitHubSettings";
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}
