using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalBlog.Application.DTOs;
using PersonalBlog.Application.Interfaces.Services;

namespace PersonalBlog.Web.Pages.Posts;

public class DetailsModel : PageModel
{
    private readonly IPostService _postService;

    public DetailsModel(IPostService postService)
    {
        _postService = postService;
    }

    public PostDto? Post { get; private set; }

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            Post = await _postService.GetPostByIdAsync(id);
            return Page();
        }
        catch
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostAddCommentAsync(Guid id, string author, string content)
    {
        if (string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(content))
        {
            ErrorMessage = "Author and content are required.";
            return RedirectToPage(new { id });
        }

        try
        {
            await _postService.AddCommentAsync(id, new CreateCommentDto
            {
                Author = author,
                Content = content
            });
            StatusMessage = "Comment added.";
            return RedirectToPage(new { id });
        }
        catch
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostUpdateCommentAsync(Guid id, Guid commentId, string author, string content)
    {
        if (string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(content))
        {
            ErrorMessage = "Author and content are required.";
            return RedirectToPage(new { id });
        }

        try
        {
            await _postService.UpdateCommentAsync(id, new UpdateCommentDto
            {
                Id = commentId,
                Author = author,
                Content = content
            });
            StatusMessage = "Comment updated.";
            return RedirectToPage(new { id });
        }
        catch
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostDeleteCommentAsync(Guid id, Guid commentId)
    {
        try
        {
            await _postService.RemoveCommentAsync(id, commentId);
            StatusMessage = "Comment deleted.";
            return RedirectToPage(new { id });
        }
        catch
        {
            return NotFound();
        }
    }
}
