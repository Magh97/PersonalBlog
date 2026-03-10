using Moq;
using PersonalBlog.Application.DTOs;
using PersonalBlog.Application.Services;
using PersonalBlog.Domain.Entities;
using PersonalBlog.Domain.Interfaces.Repositories;

namespace PersonalBlog.Application.Tests;

public class PostServiceTests
{
    private readonly Mock<IPostRepository> _postRepositoryMock = new();
    private readonly Mock<ICommentRepository> _commentRepositoryMock = new();

    private PostService CreateService() =>
        new(_postRepositoryMock.Object, _commentRepositoryMock.Object);

    [Fact]
    public async Task CreatePostAsync_ShouldAddPostToRepository()
    {
        var service = CreateService();
        var dto = new CreatePostDto { Title = "Test title", Content = "Test content" };

        await service.CreatePostAsync(dto);

        _postRepositoryMock.Verify(r => r.AddAsync(It.Is<Post>(p =>
            p.Id != Guid.Empty &&
            p.Title == dto.Title &&
            p.Content == dto.Content)), Times.Once);
    }

    [Fact]
    public async Task UpdatePostAsync_ShouldUpdatePost_WhenPostExists()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var existingPost = new Post
        {
            Id = postId,
            Title = "Old",
            Content = "Old content",
            PublishedDate = DateTime.UtcNow,
            Comments = new List<Comment>()
        };

        var dto = new UpdatePostDto
        {
            Id = postId,
            Title = "Updated title",
            Content = "Updated content"
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(existingPost);

        await service.UpdatePostAsync(dto);

        _postRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Post>(p =>
            p.Id == postId &&
            p.Title == "Updated title" &&
            p.Content == "Updated content")), Times.Once);
    }

    [Fact]
    public async Task UpdatePostAsync_ShouldThrow_WhenPostDoesNotExist()
    {
        var service = CreateService();
        var dto = new UpdatePostDto
        {
            Id = Guid.NewGuid(),
            Title = "Updated title",
            Content = "Updated content"
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(dto.Id)).ReturnsAsync((Post?)null);

        await Assert.ThrowsAsync<Exception>(() => service.UpdatePostAsync(dto));

        _postRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Post>()), Times.Never);
    }

    [Fact]
    public async Task DeletePostAsync_ShouldDeletePost_WhenPostExists()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var existingPost = new Post
        {
            Id = postId,
            Title = "To delete",
            Content = "Content",
            PublishedDate = DateTime.UtcNow,
            Comments = new List<Comment>()
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(existingPost);

        await service.DeletePostAsync(postId);

        _postRepositoryMock.Verify(r => r.DeleteAsync(postId), Times.Once);
    }

    [Fact]
    public async Task DeletePostAsync_ShouldThrow_WhenPostDoesNotExist()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync((Post?)null);

        await Assert.ThrowsAsync<Exception>(() => service.DeletePostAsync(postId));

        _postRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetPostByIdAsync_ShouldReturnPostDto_WhenPostExists()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var post = new Post
        {
            Id = postId,
            Title = "Test Post",
            Content = "Test Content",
            PublishedDate = DateTime.UtcNow,
            Comments = new List<Comment>
            {
                new() { Id = Guid.NewGuid(), Author = "John", Content = "Comment1", PostedDate = DateTime.UtcNow, PostId = postId }
            }
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);

        var result = await service.GetPostByIdAsync(postId);

        Assert.NotNull(result);
        Assert.Equal(postId, result.Id);
        Assert.Equal("Test Post", result.Title);
        Assert.Equal("Test Content", result.Content);
        Assert.Single(result.Comments);
        Assert.Equal("John", result.Comments[0].Author);
    }

    [Fact]
    public async Task GetPostByIdAsync_ShouldThrow_WhenPostDoesNotExist()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync((Post?)null);

        await Assert.ThrowsAsync<Exception>(() => service.GetPostByIdAsync(postId));
    }

    [Fact]
    public async Task GetAllPostsAsync_ShouldMapDomainPostsToPostDtos()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var posts = new List<Post>
        {
            new()
            {
                Id = postId,
                Title = "Title 1",
                Content = "Content 1",
                PublishedDate = DateTime.UtcNow,
                Comments = new List<Comment>
                {
                    new() { Id = Guid.NewGuid(), Author = "Ana", Content = "Nice", PostedDate = DateTime.UtcNow, PostId = postId }
                }
            }
        };

        _postRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(posts);

        var result = (await service.GetAllPostsAsync()).ToList();

        Assert.Single(result);
        Assert.Equal("Title 1", result[0].Title);
        Assert.Equal("Content 1", result[0].Content);
        Assert.Single(result[0].Comments);
        Assert.Equal("Ana", result[0].Comments[0].Author);
    }

    [Fact]
    public async Task AddCommentAsync_ShouldAddCommentAndReturnUpdatedPost()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var commentDto = new CreateCommentDto { Author = "John", Content = "Great post" };

        var post = new Post
        {
            Id = postId,
            Title = "Post",
            Content = "Body",
            PublishedDate = DateTime.UtcNow,
            Comments = new List<Comment>()
        };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);

        _commentRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Comment>()))
            .Callback<Comment>(c =>
            {
                post.Comments.Add(c);
            })
            .Returns(Task.CompletedTask);

        var result = await service.AddCommentAsync(postId, commentDto);

        _commentRepositoryMock.Verify(r => r.AddAsync(It.Is<Comment>(c =>
            c.PostId == postId &&
            c.Author == "John" &&
            c.Content == "Great post")), Times.Once);
        Assert.Single(result.Comments);
        Assert.Equal("John", result.Comments[0].Author);
    }

    [Fact]
    public async Task AddCommentAsync_ShouldThrow_WhenPostDoesNotExist()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var commentDto = new CreateCommentDto { Author = "John", Content = "Great post" };

        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync((Post?)null);

        await Assert.ThrowsAsync<Exception>(() => service.AddCommentAsync(postId, commentDto));

        _commentRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Comment>()), Times.Never);
    }

    [Fact]
    public async Task RemoveCommentAsync_ShouldRemoveCommentAndReturnUpdatedPost()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var commentId = Guid.NewGuid();

        var comment = new Comment
        {
            Id = commentId,
            PostId = postId,
            Author = "John",
            Content = "To delete",
            PostedDate = DateTime.UtcNow
        };

        var post = new Post
        {
            Id = postId,
            Title = "Post",
            Content = "Body",
            PublishedDate = DateTime.UtcNow,
            Comments = new List<Comment>()
        };

        _commentRepositoryMock.Setup(r => r.GetByIdAsync(commentId)).ReturnsAsync(comment);
        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);

        var result = await service.RemoveCommentAsync(postId, commentId);

        _commentRepositoryMock.Verify(r => r.DeleteAsync(commentId), Times.Once);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task RemoveCommentAsync_ShouldThrow_WhenCommentDoesNotExist()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var commentId = Guid.NewGuid();

        _commentRepositoryMock.Setup(r => r.GetByIdAsync(commentId)).ReturnsAsync((Comment?)null);

        await Assert.ThrowsAsync<Exception>(() => service.RemoveCommentAsync(postId, commentId));

        _commentRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveCommentAsync_ShouldThrow_WhenCommentDoesNotBelongToPost()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var commentId = Guid.NewGuid();
        var differentPostId = Guid.NewGuid();

        var comment = new Comment
        {
            Id = commentId,
            PostId = differentPostId,
            Author = "John",
            Content = "Comment",
            PostedDate = DateTime.UtcNow
        };

        _commentRepositoryMock.Setup(r => r.GetByIdAsync(commentId)).ReturnsAsync(comment);

        await Assert.ThrowsAsync<Exception>(() => service.RemoveCommentAsync(postId, commentId));

        _commentRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCommentAsync_ShouldUpdateCommentAndReturnUpdatedPost()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var commentId = Guid.NewGuid();

        var comment = new Comment
        {
            Id = commentId,
            PostId = postId,
            Author = "Old Author",
            Content = "Old Content",
            PostedDate = DateTime.UtcNow
        };

        var post = new Post
        {
            Id = postId,
            Title = "Post",
            Content = "Body",
            PublishedDate = DateTime.UtcNow,
            Comments = new List<Comment> { comment }
        };

        var updateDto = new UpdateCommentDto
        {
            Id = commentId,
            Author = "New Author",
            Content = "New Content"
        };

        _commentRepositoryMock.Setup(r => r.GetByIdAsync(commentId)).ReturnsAsync(comment);
        _postRepositoryMock.Setup(r => r.GetByIdAsync(postId)).ReturnsAsync(post);

        var result = await service.UpdateCommentAsync(postId, updateDto);

        _commentRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Comment>(c =>
            c.Id == commentId &&
            c.Author == "New Author" &&
            c.Content == "New Content")), Times.Once);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task UpdateCommentAsync_ShouldThrow_WhenCommentDoesNotExist()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var updateDto = new UpdateCommentDto
        {
            Id = Guid.NewGuid(),
            Author = "Author",
            Content = "Content"
        };

        _commentRepositoryMock.Setup(r => r.GetByIdAsync(updateDto.Id)).ReturnsAsync((Comment?)null);

        await Assert.ThrowsAsync<Exception>(() => service.UpdateCommentAsync(postId, updateDto));

        _commentRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Comment>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCommentAsync_ShouldThrow_WhenCommentDoesNotBelongToPost()
    {
        var service = CreateService();
        var postId = Guid.NewGuid();
        var commentId = Guid.NewGuid();
        var differentPostId = Guid.NewGuid();

        var comment = new Comment
        {
            Id = commentId,
            PostId = differentPostId,
            Author = "Author",
            Content = "Content",
            PostedDate = DateTime.UtcNow
        };

        var updateDto = new UpdateCommentDto
        {
            Id = commentId,
            Author = "New Author",
            Content = "New Content"
        };

        _commentRepositoryMock.Setup(r => r.GetByIdAsync(commentId)).ReturnsAsync(comment);

        await Assert.ThrowsAsync<Exception>(() => service.UpdateCommentAsync(postId, updateDto));

        _commentRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Comment>()), Times.Never);
    }
}
