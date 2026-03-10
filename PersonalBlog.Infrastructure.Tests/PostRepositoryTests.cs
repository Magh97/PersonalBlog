using Microsoft.EntityFrameworkCore;
using PersonalBlog.Domain.Entities;
using PersonalBlog.Infrastructure.Repositories;

namespace PersonalBlog.Infrastructure.Tests;

public class PostRepositoryTests
{
    [Fact]
    public async Task AddAsync_ThenGetByIdAsync_ShouldReturnPost()
    {
        await using var context = CreateContext();
        var repository = new PostRepository(context);
        var postId = Guid.NewGuid();

        await repository.AddAsync(new Post
        {
            Id = postId,
            Title = "Hello",
            Content = "World",
            PublishedDate = DateTime.UtcNow
        });

        var result = await repository.GetByIdAsync(postId);

        Assert.NotNull(result);
        Assert.Equal("Hello", result!.Title);
        Assert.Equal("World", result.Content);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPostDoesNotExist_ShouldReturnNull()
    {
        await using var context = CreateContext();
        var repository = new PostRepository(context);

        var result = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllPosts()
    {
        await using var context = CreateContext();
        var repository = new PostRepository(context);

        await repository.AddAsync(new Post
        {
            Id = Guid.NewGuid(),
            Title = "P1",
            Content = "C1",
            PublishedDate = DateTime.UtcNow
        });

        await repository.AddAsync(new Post
        {
            Id = Guid.NewGuid(),
            Title = "P2",
            Content = "C2",
            PublishedDate = DateTime.UtcNow
        });

        var result = (await repository.GetAllAsync()).ToList();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistPostChanges()
    {
        await using var context = CreateContext();
        var repository = new PostRepository(context);
        var postId = Guid.NewGuid();

        await repository.AddAsync(new Post
        {
            Id = postId,
            Title = "Old",
            Content = "Old content",
            PublishedDate = DateTime.UtcNow
        });

        var existing = await repository.GetByIdAsync(postId);
        Assert.NotNull(existing);

        existing!.Title = "Updated";
        existing.Content = "Updated content";
        await repository.UpdateAsync(existing);

        var updated = await repository.GetByIdAsync(postId);

        Assert.NotNull(updated);
        Assert.Equal("Updated", updated!.Title);
        Assert.Equal("Updated content", updated.Content);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemovePost()
    {
        await using var context = CreateContext();
        var repository = new PostRepository(context);
        var postId = Guid.NewGuid();

        await repository.AddAsync(new Post
        {
            Id = postId,
            Title = "Delete me",
            Content = "To be deleted",
            PublishedDate = DateTime.UtcNow
        });

        await repository.DeleteAsync(postId);

        var result = await repository.GetByIdAsync(postId);
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenPostDoesNotExist_ShouldNotThrow()
    {
        await using var context = CreateContext();
        var repository = new PostRepository(context);

        var ex = await Record.ExceptionAsync(() => repository.DeleteAsync(Guid.NewGuid()));

        Assert.Null(ex);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"infra-posts-{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }
}
