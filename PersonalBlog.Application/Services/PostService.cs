using PersonalBlog.Application.DTOs;
using PersonalBlog.Application.Interfaces.Services;
using PersonalBlog.Domain.Interfaces.Repositories;

namespace PersonalBlog.Application.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;
    private readonly ICommentRepository _commentRepository;

    public PostService(IPostRepository postRepository, ICommentRepository commentRepository)
    {
        _postRepository = postRepository;
        _commentRepository = commentRepository;
    }

    #region IPostService Implementation - posts 
    public async Task CreatePostAsync(CreatePostDto createPostDto)
    {
        var post = new Domain.Entities.Post
        {
            Id = Guid.NewGuid(),
            Title = createPostDto.Title,
            Content = createPostDto.Content,
            CreatedAt = DateTime.UtcNow
        };

        await _postRepository.AddAsync(post);
    }

    public async Task UpdatePostAsync(UpdatePostDto updatePostDto)
    {
        var post = await _postRepository.GetByIdAsync(updatePostDto.Id);
        if (post == null) throw new Exception("Post not found");

        post.Title = updatePostDto.Title;
        post.Content = updatePostDto.Content;

        await _postRepository.UpdateAsync(post);
    }

    public async Task DeletePostAsync(Guid postId)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null) throw new Exception("Post not found");

        await _postRepository.DeleteAsync(post!.Id);
    }

    public async Task<PostDto> GetPostByIdAsync(Guid postId)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null) throw new Exception("Post not found");

        return new PostDto
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            PublishedDate = post.PublishedDate,
            Comments = post.Comments.Select(c => new CommentDto
            {
                Id = c.Id,
                Author = c.Author,
                Content = c.Content,
                PostedDate = c.PostedDate
            }).ToList()
        };
    }

    public async Task<IEnumerable<PostDto>> GetAllPostsAsync()
    {
        var posts = await _postRepository.GetAllAsync();
        return posts.Select(post => new PostDto
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            PublishedDate = post.PublishedDate,
            Comments = post.Comments.Select(c => new CommentDto
            {
                Id = c.Id,
                Author = c.Author,
                Content = c.Content,
                PostedDate = c.PostedDate
            }).ToList()
        });
    }
    #endregion

    #region IPostService Implementation - comments

    public async Task<PostDto> AddCommentAsync(Guid postId, CreateCommentDto commentCreateDto)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null) throw new Exception("Post not found");

        var comment = new Domain.Entities.Comment
        {
            Id = Guid.NewGuid(),
            PostId = postId,
            Author = commentCreateDto.Author,
            Content = commentCreateDto.Content,
            PostedDate = DateTime.UtcNow
        };

        await _commentRepository.AddAsync(comment);

        return await GetPostByIdAsync(postId);
    }

    public async Task<PostDto> RemoveCommentAsync(Guid postId, Guid commentId)
    {
        var comment = await _commentRepository.GetByIdAsync(commentId);
        if (comment == null || comment.PostId != postId) throw new Exception("Comment not found");

        await _commentRepository.DeleteAsync(comment.Id);

        return await GetPostByIdAsync(postId);
    }

    public async Task<PostDto> UpdateCommentAsync(Guid postId, UpdateCommentDto commentUpdateDto)
    {
        var comment = await _commentRepository.GetByIdAsync(commentUpdateDto.Id);
        if (comment == null || comment.PostId != postId) throw new Exception("Comment not found");

        comment.Author = commentUpdateDto.Author;
        comment.Content = commentUpdateDto.Content;

        await _commentRepository.UpdateAsync(comment);

        return await GetPostByIdAsync(postId);
    }
    #endregion

    #region Private methods
    #endregion
}