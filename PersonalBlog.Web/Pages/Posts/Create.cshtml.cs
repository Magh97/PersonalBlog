using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalBlog.Application.DTOs;
using PersonalBlog.Application.Interfaces.Services;

namespace PersonalBlog.Web.Pages.Posts;

public class CreateModel : PageModel
{
    private readonly IPostService _postService;

    public CreateModel(IPostService postService)
    {
        _postService = postService;
    }

    [BindProperty]
    public CreatePostDto Input { get; set; } = new();

    public void OnGet()
    {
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

        await _postService.CreatePostAsync(Input);
        TempData["StatusMessage"] = "Post created successfully.";
        return RedirectToPage("Index");
    }
}
