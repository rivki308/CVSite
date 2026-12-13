
namespace CVSite.Service.DTOs
{
    public class SearchRepositoryDto
    {
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Owner { get; set; } = string.Empty;

        public string Language { get; set; } = string.Empty;

        public int Stars { get; set; }

        public string RepositoryUrl { get; set; } = string.Empty;
    }
}
