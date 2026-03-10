namespace PersonalBlog.Application.DTOs;

public class PostDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
}