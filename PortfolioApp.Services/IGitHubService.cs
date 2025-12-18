using PortfolioApp.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortfolioApp.Services
{
    public interface IGitHubService
    {
        Task<List<RepositoryDetails>> GetPortfolioAsync();
        Task<List<RepositoryDetails>> SearchRepositoriesAsync(string? repoName, string? language, string? username);
    }
}
