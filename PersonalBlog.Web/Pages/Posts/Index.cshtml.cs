using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalBlog.Application.DTOs;
using PersonalBlog.Application.Interfaces.Services;

namespace PersonalBlog.Web.Pages.Posts;

public class IndexModel : PageModel
{
    private readonly IPostService _postService;

    public IndexModel(IPostService postService)
    {
        _postService = postService;
    }

    public IReadOnlyList<PostDto> Posts { get; private set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        var posts = await _postService.GetAllPostsAsync();
        Posts = posts.OrderByDescending(p => p.PublishedDate).ToList();
    }
}
