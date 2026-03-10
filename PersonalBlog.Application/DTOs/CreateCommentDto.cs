namespace PersonalBlog.Application.DTOs;

public class CreateCommentDto
{
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}