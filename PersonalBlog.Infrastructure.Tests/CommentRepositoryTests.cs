using Microsoft.EntityFrameworkCore;
using PersonalBlog.Domain.Entities;
using PersonalBlog.Infrastructure.Repositories;

namespace PersonalBlog.Infrastructure.Tests;

public class CommentRepositoryTests
{
    [Fact]
    public async Task GetByIdAsync_WhenCommentDoesNotExist_ShouldReturnNull()
    {
        await using var context = CreateContext();
        var repository = new CommentRepository(context);

        var result = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_WhenNoComments_ShouldReturnEmpty()
    {
        await using var context = CreateContext();
        var repository = new CommentRepository(context);

        var result = await repository.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_ThenGetAllAsync_ShouldContainComment()
    {
        await using var context = CreateContext();
        var postRepository = new PostRepository(context);
        var commentRepository = new CommentRepository(context);
        var postId = Guid.NewGuid();

        await postRepository.AddAsync(new Post
        {
            Id = postId,
            Title = "Post",
            Content = "Body",
            PublishedDate = DateTime.UtcNow
        });

        await commentRepository.AddAsync(new Comment
        {
            Id = Guid.NewGuid(),
            PostId = postId,
            Author = "Ana",
            Content = "Nice article",
            PostedDate = DateTime.UtcNow
        });

        var result = (await commentRepository.GetAllAsync()).ToList();

        Assert.Single(result);
        Assert.Equal("Ana", result[0].Author);
        Assert.Equal("Nice article", result[0].Content);
    }

    [Fact]
    public async Task AddAsync_ThenGetByIdAsync_ShouldReturnComment()
    {
        await using var context = CreateContext();
        var postRepository = new PostRepository(context);
        var commentRepository = new CommentRepository(context);
        var postId = Guid.NewGuid();
        var commentId = Guid.NewGuid();

        await postRepository.AddAsync(new Post
        {
            Id = postId,
            Title = "Post",
            Content = "Body",
            PublishedDate = DateTime.UtcNow
        });

        await commentRepository.AddAsync(new Comment
        {
            Id = commentId,
            PostId = postId,
            Author = "Ana",
            Content = "Nice article",
            PostedDate = DateTime.UtcNow
        });

        var result = await commentRepository.GetByIdAsync(commentId);

        Assert.NotNull(result);
        Assert.Equal("Ana", result!.Author);
        Assert.Equal("Nice article", result.Content);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistCommentChanges()
    {
        await using var context = CreateContext();
        var postRepository = new PostRepository(context);
        var commentRepository = new CommentRepository(context);
        var postId = Guid.NewGuid();
        var commentId = Guid.NewGuid();

        await postRepository.AddAsync(new Post
        {
            Id = postId,
            Title = "Post",
            Content = "Body",
            PublishedDate = DateTime.UtcNow
        });

        await commentRepository.AddAsync(new Comment
        {
            Id = commentId,
            PostId = postId,
            Author = "Ana",
            Content = "Old",
            PostedDate = DateTime.UtcNow
        });

        var existing = await commentRepository.GetByIdAsync(commentId);
        Assert.NotNull(existing);

        existing!.Content = "Updated";
        await commentRepository.UpdateAsync(existing);

        var updated = await commentRepository.GetByIdAsync(commentId);
        Assert.NotNull(updated);
        Assert.Equal("Updated", updated!.Content);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveComment()
    {
        await using var context = CreateContext();
        var postRepository = new PostRepository(context);
        var commentRepository = new CommentRepository(context);
        var postId = Guid.NewGuid();
        var commentId = Guid.NewGuid();

        await postRepository.AddAsync(new Post
        {
            Id = postId,
            Title = "Post",
            Content = "Body",
            PublishedDate = DateTime.UtcNow
        });

        await commentRepository.AddAsync(new Comment
        {
            Id = commentId,
            PostId = postId,
            Author = "Ana",
            Content = "To delete",
            PostedDate = DateTime.UtcNow
        });

        await commentRepository.DeleteAsync(commentId);

        var result = await commentRepository.GetByIdAsync(commentId);
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenCommentDoesNotExist_ShouldNotThrow()
    {
        await using var context = CreateContext();
        var repository = new CommentRepository(context);

        var ex = await Record.ExceptionAsync(() => repository.DeleteAsync(Guid.NewGuid()));

        Assert.Null(ex);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"infra-comments-{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }
}
