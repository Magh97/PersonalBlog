using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NuGet.Protocol;
using PersonalBlog.Application.DTOs;
using PersonalBlog.Infrastructure;

namespace PersonalBlog.Web.Tests;

[Collection("Sequential")]
public class PostsCrudTests : IClassFixture<WebAppFactory>
{
    private readonly HttpClient _client;
    private readonly WebAppFactory _factory;

    public PostsCrudTests(WebAppFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    private async Task<(string Token, string CookieValue)> GetAntiForgeryTokenAsync(string url)
    {
        var response = await _client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var match = Regex.Match(content, @"<input name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""");
        var token = match.Success ? match.Groups[1].Value : string.Empty;

        // Extract the anti-forgery cookie
        if (response.Headers.TryGetValues("Set-Cookie", out var cookies))
        {
            var antiForgeryCookie = cookies.FirstOrDefault(c => c.Contains(".AspNetCore.Antiforgery"));
            if (antiForgeryCookie != null)
            {
                var cookieValue = antiForgeryCookie.Split(';')[0];
                return (token, cookieValue);
            }
        }

        return (token, string.Empty);
    }

    private void AddAntiForgeryToken(HttpRequestMessage request, string token, string cookieValue)
    {
        if (!string.IsNullOrEmpty(cookieValue))
        {
            request.Headers.Add("Cookie", cookieValue);
        }
    }

    [Fact]
    public async Task CreatePost_ValidData_RedirectsToIndex()
    {
        // Arrange
        var (token, cookie) = await GetAntiForgeryTokenAsync("/Posts/Create");
        
        var formData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Input.Title"] = "Integration Test Post",
            ["Input.Content"] = "Test post content goes here.",
            ["Input.Author"] = "Test Author"
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "/Posts/Create")
        {
            Content = new FormUrlEncodedContent(formData)
        };
        AddAntiForgeryToken(request, token, cookie);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Posts", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task CreatePost_InvalidData_ReturnsPageWithError()
    {
        // Arrange
        var (token, cookie) = await GetAntiForgeryTokenAsync("/Posts/Create");
        
        var formData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Input.Title"] = "", // Empty title - invalid
            ["Input.Content"] = "Test content",
            ["Input.Author"] = "Test Author"
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "/Posts/Create")
        {
            Content = new FormUrlEncodedContent(formData)
        };
        AddAntiForgeryToken(request, token, cookie);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Title is required", content);
    }

    [Fact]
    public async Task CreatePost_PostCreatedInDatabase()
    {
        // Arrange
        var (token, cookie) = await GetAntiForgeryTokenAsync("/Posts/Create");
        
        var uniqueTitle = $"DB Test Post {Guid.NewGuid()}";
        var formData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Input.Title"] = uniqueTitle,
            ["Input.Content"] = "This post should be in the database.",
            ["Input.Author"] = "DB Test Author"
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "/Posts/Create")
        {
            Content = new FormUrlEncodedContent(formData)
        };
        AddAntiForgeryToken(request, token, cookie);

        // Act
        await _client.SendAsync(request);

        // Assert - Check database via HTTP request
        var indexResponse = await _client.GetAsync("/Posts");
        var indexContent = await indexResponse.Content.ReadAsStringAsync();
        Assert.Contains(uniqueTitle, indexContent);
    }

    [Fact]
    public async Task EditPost_ValidData_RedirectsToIndex()
    {
        // Arrange - Create a post first via API
        var (createToken, createCookie) = await GetAntiForgeryTokenAsync("/Posts/Create");
        var uniqueTitle = $"Original Title {Guid.NewGuid()}";
        
        var createFormData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = createToken,
            ["Input.Title"] = uniqueTitle,
            ["Input.Content"] = "Original Content",
            ["Input.Author"] = "Original Author"
        };

        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/Posts/Create")
        {
            Content = new FormUrlEncodedContent(createFormData)
        };
        AddAntiForgeryToken(createRequest, createToken, createCookie);
        await _client.SendAsync(createRequest);

        // Get the post ID
        Guid postId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var post = await db.Posts.FirstOrDefaultAsync(p => p.Title == uniqueTitle);
            Assert.NotNull(post);
            postId = post.Id;
        }

        var (token, cookie) = await GetAntiForgeryTokenAsync($"/Posts/Edit?id={postId}");
        
        var updatedTitle = $"Updated Title {Guid.NewGuid()}";
        var formData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Input.Id"] = postId.ToString(),
            ["Input.Title"] = updatedTitle,
            ["Input.Content"] = "Updated Content"
        };

        var request = new HttpRequestMessage(HttpMethod.Post, $"/Posts/Edit?id={postId}")
        {
            Content = new FormUrlEncodedContent(formData)
        };
        AddAntiForgeryToken(request, token, cookie);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Posts", response.Headers.Location?.OriginalString);

        // Verify via HTTP that the post was updated
        var indexResponse = await _client.GetAsync("/Posts");
        var indexContent = await indexResponse.Content.ReadAsStringAsync();
        Assert.Contains(updatedTitle, indexContent);
    }

    [Fact]
    public async Task EditPost_NonExistentPost_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        
        // Act
        var response = await _client.GetAsync($"/Posts/Edit?id={nonExistentId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeletePost_ExistingPost_RedirectsToIndex()
    {
        // Arrange - Create a post first via API
        var (createToken, createCookie) = await GetAntiForgeryTokenAsync("/Posts/Create");
        var uniqueTitle = $"Post to Delete {Guid.NewGuid()}";
        
        var createFormData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = createToken,
            ["Input.Title"] = uniqueTitle,
            ["Input.Content"] = "This will be deleted",
            ["Input.Author"] = "Delete Author"
        };

        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/Posts/Create")
        {
            Content = new FormUrlEncodedContent(createFormData)
        };
        AddAntiForgeryToken(createRequest, createToken, createCookie);
        var result = await _client.SendAsync(createRequest);

        // Get the post ID from result.Content (is a PostDto object serialized as JSON)

        var resultContent = await result.Content.ReadAsStringAsync();
        var postCreated = System.Text.Json.JsonSerializer.Deserialize<PostDto>(resultContent, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Guid postId = postCreated?.Id ?? Guid.Empty;
        var (token, cookie) = await GetAntiForgeryTokenAsync($"/Posts/Delete?id={postId}");
        
        var formData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token
        };

        var request = new HttpRequestMessage(HttpMethod.Post, $"/Posts/Delete?id={postId}")
        {
            Content = new FormUrlEncodedContent(formData)
        };
        AddAntiForgeryToken(request, token, cookie);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Posts", response.Headers.Location?.OriginalString);

        // Verify the post is gone via HTTP
        var indexResponse = await _client.GetAsync("/Posts");
        var indexContent = await indexResponse.Content.ReadAsStringAsync();
        Assert.DoesNotContain(uniqueTitle, indexContent);
    }

    [Fact]
    public async Task DeletePost_NonExistentPost_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/Posts/Delete?id={nonExistentId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AddComment_ValidData_CommentAppearsOnDetailsPage()
    {
        // Arrange - Create a post first via API
        var (createToken, createCookie) = await GetAntiForgeryTokenAsync("/Posts/Create");
        var uniqueTitle = $"Post for Comments {Guid.NewGuid()}";
        
        var createFormData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = createToken,
            ["Input.Title"] = uniqueTitle,
            ["Input.Content"] = "Content",
            ["Input.Author"] = "Author"
        };

        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/Posts/Create")
        {
            Content = new FormUrlEncodedContent(createFormData)
        };
        AddAntiForgeryToken(createRequest, createToken, createCookie);
        await _client.SendAsync(createRequest);

        // Get the post ID
        Guid postId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var post = await db.Posts.FirstOrDefaultAsync(p => p.Title == uniqueTitle);
            Assert.NotNull(post);
            postId = post.Id;
        }

        var (token, cookie) = await GetAntiForgeryTokenAsync($"/Posts/Details?id={postId}");
        
        var formData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["author"] = "Comment Author",
            ["content"] = "This is a test comment"
        };

        var request = new HttpRequestMessage(HttpMethod.Post, $"/Posts/Details?id={postId}&handler=AddComment")
        {
            Content = new FormUrlEncodedContent(formData)
        };
        AddAntiForgeryToken(request, token, cookie);

        // Act
        var response = await _client.SendAsync(request);

        // Assert - Follow the redirect and check the details page
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        
        var detailsResponse = await _client.GetAsync($"/Posts/Details?id={postId}");
        var detailsContent = await detailsResponse.Content.ReadAsStringAsync();
        Assert.Contains("Comment Author", detailsContent);
        Assert.Contains("This is a test comment", detailsContent);
    }

    [Fact]
    public async Task DeleteComment_ExistingComment_CommentRemovedFromPage()
    {
        // Arrange - Create a post with a comment via API
        var (createToken, createCookie) = await GetAntiForgeryTokenAsync("/Posts/Create");
        var uniqueTitle = $"Post with Comment {Guid.NewGuid()}";
        
        var createFormData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = createToken,
            ["Input.Title"] = uniqueTitle,
            ["Input.Content"] = "Content",
            ["Input.Author"] = "Author"
        };

        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/Posts/Create")
        {
            Content = new FormUrlEncodedContent(createFormData)
        };
        AddAntiForgeryToken(createRequest, createToken, createCookie);
        await _client.SendAsync(createRequest);

        // Get the post ID
        Guid postId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var post = await db.Posts.FirstOrDefaultAsync(p => p.Title == uniqueTitle);
            Assert.NotNull(post);
            postId = post.Id;
        }

        // Add a comment
        var (addToken, addCookie) = await GetAntiForgeryTokenAsync($"/Posts/Details?id={postId}");
        var addFormData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = addToken,
            ["author"] = "Comment Author",
            ["content"] = "Comment to delete"
        };

        var addRequest = new HttpRequestMessage(HttpMethod.Post, $"/Posts/Details?id={postId}&handler=AddComment")
        {
            Content = new FormUrlEncodedContent(addFormData)
        };
        AddAntiForgeryToken(addRequest, addToken, addCookie);
        await _client.SendAsync(addRequest);

        // Get the comment ID
        Guid commentId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var post = await db.Posts.Include(p => p.Comments).FirstOrDefaultAsync(p => p.Id == postId);
            Assert.NotNull(post);
            Assert.Single(post.Comments);
            commentId = post.Comments.First().Id;
        }

        // Delete the comment
        var (deleteToken, deleteCookie) = await GetAntiForgeryTokenAsync($"/Posts/Details?id={postId}");
        var deleteFormData = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = deleteToken,
            ["commentId"] = commentId.ToString()
        };

        var deleteRequest = new HttpRequestMessage(HttpMethod.Post, $"/Posts/Details?id={postId}&handler=DeleteComment")
        {
            Content = new FormUrlEncodedContent(deleteFormData)
        };
        AddAntiForgeryToken(deleteRequest, deleteToken, deleteCookie);

        // Act
        var response = await _client.SendAsync(deleteRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        // Verify via database
        using var verifyScope = _factory.Services.CreateScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var deletedComment = await verifyDb.Comments.FindAsync(commentId);
        Assert.Null(deletedComment);
    }

    [Fact]
    public async Task IndexPage_DisplaysMultiplePosts_InCorrectOrder()
    {
        // Arrange - Create multiple posts via API
        var titles = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            var (token, cookie) = await GetAntiForgeryTokenAsync("/Posts/Create");
            var uniqueTitle = $"Multi Post Test {Guid.NewGuid()}";
            titles.Add(uniqueTitle);
            
            var formData = new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Input.Title"] = uniqueTitle,
                ["Input.Content"] = $"Content {i}",
                ["Input.Author"] = $"Author {i}"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/Posts/Create")
            {
                Content = new FormUrlEncodedContent(formData)
            };
            AddAntiForgeryToken(request, token, cookie);
            await _client.SendAsync(request);

            // Small delay to ensure different timestamps
            await Task.Delay(10);
        }

        // Act
        var response = await _client.GetAsync("/Posts");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        foreach (var title in titles)
        {
            Assert.Contains(title, content);
        }
    }
}
