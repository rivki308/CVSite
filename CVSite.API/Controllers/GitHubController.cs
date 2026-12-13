
using Microsoft.AspNetCore.Mvc;
using CVSite.Service;

namespace CVSite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GitHubController : ControllerBase
    {
        private readonly GitHubService _gitHubService;

        public GitHubController(GitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }


        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var repositories = await _gitHubService.GetPortfolio();

            return Ok(repositories);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories(
    [FromQuery] string? repositoryName = null,
    [FromQuery] string? language = null,
    [FromQuery] string? username = null)
        {
            var repositories = await _gitHubService.SearchRepositories(
                repositoryName,
                language,
                username);

            return Ok(repositories);
        }

    }


}
