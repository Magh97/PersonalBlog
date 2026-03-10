using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalBlog.Application.DTOs;
using PersonalBlog.Application.Interfaces.Services;

namespace PersonalBlog.Web.Pages.Posts;

public class EditModel : PageModel
{
    private readonly IPostService _postService;

    public EditModel(IPostService postService)
    {
        _postService = postService;
    }

    [BindProperty]
    public UpdatePostDto Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            var post = await _postService.GetPostByIdAsync(id);
            Input = new UpdatePostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content
            };
            return Page();
        }
        catch
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.Title))
        {
            ModelState.AddModelError("Input.Title", "Title is required.");
        }

        if (string.IsNullOrWhiteSpace(Input.Content))
        {
            ModelState.AddModelError("Input.Content", "Content is required.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _postService.UpdatePostAsync(Input);
            TempData["StatusMessage"] = "Post updated successfully.";
            return RedirectToPage("Index");
        }
        catch
        {
            return NotFound();
        }
    }
}
