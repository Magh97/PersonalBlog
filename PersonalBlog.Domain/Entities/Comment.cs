namespace PersonalBlog.Domain.Entities;

public class Comment: BaseEntity
{
    public string Author { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateTime PostedDate { get; set; }
    public Guid PostId { get; set; }
    public Post Post { get; set; } = null!;
}