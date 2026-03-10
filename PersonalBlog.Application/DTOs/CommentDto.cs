namespace PersonalBlog.Application.DTOs;

public class CommentDto
{
    public Guid Id { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime PostedDate { get; set; }
}