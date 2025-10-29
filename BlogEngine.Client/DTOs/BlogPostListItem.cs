using System.ComponentModel.DataAnnotations;

namespace BlogEngine.Client.DTOs
{
    public class BlogPostListItem
    {
        public string? Id { get; set; }
        [Required]
        [MinLength(5)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime PublishDate { get; set; }
        public Category? Category { get; set; }
        public List<Tag> Tags { get; set; } = new();
    }
}
