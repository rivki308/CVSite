namespace CVSite.Service.DTOs
{
    public class PortfolioRepositoryDto
    {
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string PrimaryLanguage { get; set; } = string.Empty;

        public IReadOnlyDictionary<string, long> Languages { get; set; } = new Dictionary<string, long>();
        public int Stars { get; set; }

        public int PullRequestsCount { get; set; }

        public string LastCommit { get; set; } = string.Empty;

        public string RepositoryUrl { get; set; } = string.Empty;

        public string WebsiteUrl { get; set; } = string.Empty;
    }
}
