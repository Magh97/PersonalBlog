using System.Net;

namespace PersonalBlog.Web.Tests;

[Collection("Sequential")]
public class BasicPageTests : IClassFixture<WebAppFactory>
{
    private readonly HttpClient _client;

    public BasicPageTests(WebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HomePage_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/");

        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task HomePage_ContainsExpectedContent()
    {
        var response = await _client.GetAsync("/");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("Welcome", content);
    }

    [Fact]
    public async Task PostsIndexPage_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/Posts");

        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostsIndexPage_ContainsPostsTitle()
    {
        var response = await _client.GetAsync("/Posts");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("Posts", content);
    }

    [Fact]
    public async Task CreatePostPage_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/Posts/Create");

        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PrivacyPage_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/Privacy");

        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task NonExistentPage_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/NonExistentPage");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
