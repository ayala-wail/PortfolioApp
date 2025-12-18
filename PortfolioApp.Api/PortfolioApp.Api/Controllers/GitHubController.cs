using Microsoft.AspNetCore.Mvc;
using PortfolioApp.Services;
using PortfolioApp.Services.Models;

namespace PortfolioApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        // הזרקת השירות שיצרנו בשלבים הקודמים
        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<ActionResult<List<RepositoryDetails>>> GetPortfolio()
        {
            var portfolio = await _gitHubService.GetPortfolioAsync();
            return Ok(portfolio);
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<RepositoryDetails>>> Search([FromQuery] string? name, [FromQuery] string? language, [FromQuery] string? user)
        {
            var results = await _gitHubService.SearchRepositoriesAsync(name, language, user);
            return Ok(results);
        }
    }
}