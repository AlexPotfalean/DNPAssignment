using ApiContracts;

namespace BlazorApp.Services;

public interface IPostService
{
    Task<PostDto> AddPostAsync(CreatePostDto request);
    Task<PostDto> GetPostAsync(int id, bool includeAuthor = false, bool includeComments = false);
    Task<List<PostDto>> GetPostsAsync();
    Task DeletePostAsync(int id);
}
