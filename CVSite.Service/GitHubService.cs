using CVSite.Service.DTOs;
using Microsoft.Extensions.Options;
using Octokit;
using Microsoft.Extensions.Caching.Memory;

namespace CVSite.Service
{
    public class GitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _username;
        private readonly IMemoryCache _cache;

        public GitHubService(
            IOptions<GitHubOptions> options,
            IMemoryCache cache)
        {
            var settings = options.Value;
            _cache = cache;
            _username = settings.Username;

            _client = new GitHubClient(
                new ProductHeaderValue("CVSite"))
            {
                Credentials = new Credentials(settings.Token)
            };
        }


        public async Task<IReadOnlyList<PortfolioRepositoryDto>> GetPortfolio()
        {
            const string cacheKey = "GitHubPortfolio";

            var repositories = await _client.Repository.GetAllForUser(_username);

            var latestUpdate = repositories
                .Max(r => r.UpdatedAt);

            if (_cache.TryGetValue(
                cacheKey,
                out IReadOnlyList<PortfolioRepositoryDto>? cachedPortfolio)
                && cachedPortfolio is not null
                && _cache.TryGetValue(
                    "GitHubPortfolioLastUpdate",
                    out DateTimeOffset cachedLastUpdate)
                && cachedLastUpdate == latestUpdate)
            {
                return cachedPortfolio;
            }

            var portfolio = new List<PortfolioRepositoryDto>();

            foreach (var repository in repositories)
            {
                var languages = await GetRepositoryLanguages(
                    repository.Owner.Login,
                    repository.Name);

                var lastCommit = await GetLastCommit(
    repository.Owner.Login,
    repository.Name);
                var pullRequestsCount = await GetPullRequestsCount(
    repository.Owner.Login,
    repository.Name);

                var repositoryDto = new PortfolioRepositoryDto
                {
                    Name = repository.Name,
                    Description = repository.Description ?? string.Empty,
                    PrimaryLanguage = repository.Language ?? string.Empty,
                    Languages = languages,
                    Stars = repository.StargazersCount,
                    RepositoryUrl = repository.HtmlUrl,
                    WebsiteUrl = repository.Homepage ?? string.Empty,
                    LastCommit = lastCommit,
                    PullRequestsCount = pullRequestsCount,
                };

                portfolio.Add(repositoryDto);
            }

            _cache.Set(cacheKey, portfolio, TimeSpan.FromMinutes(10));
            _cache.Set(
    "GitHubPortfolioLastUpdate",
    latestUpdate,
    TimeSpan.FromMinutes(10));
            return portfolio;
        }
        public async Task<Dictionary<string, long>> GetRepositoryLanguages(
            string owner,
            string repositoryName)
        {
            var languages = await _client.Repository.GetAllLanguages(
                owner,
                repositoryName);

            return languages.ToDictionary(
                x => x.Name,
                x => (long)x.NumberOfBytes);
        }

        public async Task<string> GetLastCommit(
    string owner,
    string repositoryName)
        {
            var commits = await _client.Repository.Commit.GetAll(
                owner,
                repositoryName);

            return commits.FirstOrDefault()?.Commit.Message
                ?? string.Empty;
        }


        public async Task<int> GetPullRequestsCount(
    string owner,
    string repositoryName)
        {
            var pullRequests = await _client.PullRequest.GetAllForRepository(
                owner,
                repositoryName,
                new PullRequestRequest
                {
                    State = ItemStateFilter.All
                });

            return pullRequests.Count;
        }


        public async Task<IReadOnlyList<SearchRepositoryDto>> SearchRepositories(
            string? repositoryName = null,
            string? language = null,
            string? username = null)
        {
            var request = new SearchRepositoriesRequest();

            var searchTerms = new List<string>();

            if (!string.IsNullOrWhiteSpace(repositoryName))
                searchTerms.Add(repositoryName);

            if (!string.IsNullOrWhiteSpace(language))
                searchTerms.Add($"language:{language}");

            if (!string.IsNullOrWhiteSpace(username))
                searchTerms.Add($"user:{username}");

            request = new SearchRepositoriesRequest(string.Join(" ", searchTerms));

            var result = await _client.Search.SearchRepo(request);

            return result.Items.Select(repository => new SearchRepositoryDto
            {
                Name = repository.Name,
                Description = repository.Description ?? string.Empty,
                Owner = repository.Owner.Login,
                Language = repository.Language ?? string.Empty,
                Stars = repository.StargazersCount,
                RepositoryUrl = repository.HtmlUrl
            }).ToList();
        }

    }
}