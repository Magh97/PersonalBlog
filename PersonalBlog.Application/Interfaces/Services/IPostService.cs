using PersonalBlog.Application.DTOs;
using PersonalBlog.Domain.Entities;

namespace PersonalBlog.Application.Interfaces.Services
{
    public interface IPostService
    {
        Task CreatePostAsync(CreatePostDto postCreateDto);
        Task UpdatePostAsync(UpdatePostDto postUpdateDto);
        Task DeletePostAsync(Guid postId);
        Task<PostDto> GetPostByIdAsync(Guid postId);
        Task<IEnumerable<PostDto>> GetAllPostsAsync();

        Task<PostDto> AddCommentAsync(Guid postId, CreateCommentDto commentCreateDto);
        Task<PostDto> RemoveCommentAsync(Guid postId, Guid commentId);
        Task<PostDto> UpdateCommentAsync(Guid postId, UpdateCommentDto commentUpdateDto);
    }
}