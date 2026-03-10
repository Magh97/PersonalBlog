namespace PersonalBlog.Domain.Entities;

public class Post : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateTime PublishedDate { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}