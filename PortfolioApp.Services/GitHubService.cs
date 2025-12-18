using Microsoft.Extensions.Caching.Memory; // הוספת ה-using הזה
using Microsoft.Extensions.Options;
using Octokit;
using PortfolioApp.Services.Models;

namespace PortfolioApp.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubOptions _options;
        private readonly IMemoryCache _cache; // שדה חדש לזיכרון המטמון
        private const string PortfolioCacheKey = "GitHubPortfolio";

        public GitHubService(IOptions<GitHubOptions> options, IMemoryCache cache)
        {
            _options = options.Value;
            _cache = cache;
            _client = new GitHubClient(new ProductHeaderValue("MyPortfolioApp"));
            _client.Credentials = new Credentials(_options.Token);
        }

        public async Task<List<RepositoryDetails>> GetPortfolioAsync()
        {
            // בדיקה האם המידע כבר קיים בזיכרון (Cache)
            if (!_cache.TryGetValue(PortfolioCacheKey, out List<RepositoryDetails> portfolio))
            {
                // אם לא קיים - נשלוף מ-GitHub (הקוד הקיים שלך)
                var repos = await _client.Repository.GetAllForUser(_options.Username);
                portfolio = new List<RepositoryDetails>();

                foreach (var repo in repos)
                {
                    var languages = await _client.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);
                    var pullRequests = await _client.Repository.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name, new PullRequestRequest { State = ItemStateFilter.All });

                    portfolio.Add(new RepositoryDetails
                    {
                        Name = repo.Name,
                        Description = repo.Description,
                        HtmlUrl = repo.HtmlUrl,
                        Stars = repo.StargazersCount,
                        LastCommit = repo.UpdatedAt,
                        Languages = languages.Select(l => l.Name).ToList(),
                        PullRequestsCount = pullRequests.Count
                    });
                }

                // הגדרת זמן פקיעה לזיכרון (למשל: 5 דקות) כדי לשמור על נתונים טריים
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                // שמירה בזיכרון
                _cache.Set(PortfolioCacheKey, portfolio, cacheOptions);
            }

            return portfolio;
        }

        // מתודת החיפוש נשארת ללא שינוי (בדרך כלל לא עושים Cache לחיפוש דינמי)
        public async Task<List<RepositoryDetails>> SearchRepositoriesAsync(string? repoName, string? language, string? username)
        {
            var request = new SearchRepositoriesRequest(repoName);
            if (!string.IsNullOrEmpty(language)) request.Language = (Language)Enum.Parse(typeof(Language), language, true);
            if (!string.IsNullOrEmpty(username)) request.User = username;

            var searchResult = await _client.Search.SearchRepo(request);
            return searchResult.Items.Select(repo => new RepositoryDetails
            {
                Name = repo.Name,
                HtmlUrl = repo.HtmlUrl,
                Stars = repo.StargazersCount
            }).ToList();
        }
    }
}