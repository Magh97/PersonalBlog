using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalBlog.Application.DTOs;
using PersonalBlog.Application.Interfaces.Services;

namespace PersonalBlog.Web.Pages.Posts;

public class DeleteModel : PageModel
{
    private readonly IPostService _postService;

    public DeleteModel(IPostService postService)
    {
        _postService = postService;
    }

    public PostDto? Post { get; private set; }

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

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        try
        {
            await _postService.DeletePostAsync(id);
            TempData["StatusMessage"] = "Post deleted successfully.";
            return RedirectToPage("Index");
        }
        catch
        {
            return NotFound();
        }
    }
}
