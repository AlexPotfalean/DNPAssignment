using ApiContracts;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostRepository postRepo;
    private readonly IUserRepository userRepo;
    private readonly ICommentRepository commentRepo;

    public PostsController(
        IPostRepository postRepo,
        IUserRepository userRepo,
        ICommentRepository commentRepo)
    {
        this.postRepo = postRepo;
        this.userRepo = userRepo;
        this.commentRepo = commentRepo;
    }

    // POST /posts
    [HttpPost]
    public async Task<ActionResult<PostDto>> AddPost([FromBody] CreatePostDto request)
    {
        if (!await userRepo.GetMany().AnyAsync(u => u.Id == request.UserId))
        {
            return BadRequest($"User with id {request.UserId} does not exist.");
        }

        Post created = await postRepo.AddAsync(new Post(request.Title, request.Body, request.UserId));
        PostDto dto = ToDto(created);
        return Created($"/posts/{dto.Id}", dto);
    }

    // PUT /posts/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePost([FromRoute] int id, [FromBody] UpdatePostDto request)
    {
        Post existing = await postRepo.GetSingleAsync(id);
        existing.Title = request.Title;
        existing.Body = request.Body;
        await postRepo.UpdateAsync(existing);
        return NoContent();
    }

    // GET /posts/{id}?includeAuthor=true&includeComments=true
    // One database query: EFC joins the author and the comments for us.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PostDto>> GetPost(
        [FromRoute] int id,
        [FromQuery] bool includeAuthor = false,
        [FromQuery] bool includeComments = false)
    {
        IQueryable<Post> query = postRepo.GetMany().Where(p => p.Id == id);

        if (includeAuthor)
        {
            query = query.Include(p => p.User);
        }

        if (includeComments)
        {
            query = query.Include(p => p.Comments);
        }

        Post? post = await query.AsNoTracking().FirstOrDefaultAsync();
        if (post is null)
        {
            return NotFound($"Post with id {id} not found");
        }

        PostDto dto = ToDto(post);

        if (includeAuthor)
        {
            dto.Author = new UserDto { Id = post.User.Id, UserName = post.User.UserName };
        }

        if (includeComments)
        {
            dto.Comments = post.Comments
                .Select(c => new CommentDto
                {
                    Id = c.Id,
                    Body = c.Body,
                    UserId = c.UserId,
                    PostId = c.PostId
                })
                .ToList();
        }

        return Ok(dto);
    }

    // GET /posts?titleContains=wel&userId=1&userName=ali
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PostDto>>> GetPosts(
        [FromQuery] string? titleContains = null,
        [FromQuery] int? userId = null,
        [FromQuery] string? userName = null)
    {
        IQueryable<Post> query = postRepo.GetMany();

        if (!string.IsNullOrWhiteSpace(titleContains))
        {
            query = query.Where(p => p.Title.ToLower().Contains(titleContains.ToLower()));
        }

        if (userId is not null)
        {
            query = query.Where(p => p.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(userName))
        {
            query = query.Where(p => p.User.UserName.ToLower().Contains(userName.ToLower()));
        }

        List<PostDto> posts = await query
            .Select(p => new PostDto
            {
                Id = p.Id,
                Title = p.Title,
                Body = p.Body,
                UserId = p.UserId
            })
            .ToListAsync();

        return Ok(posts);
    }

    // GET /posts/{id}/comments
    [HttpGet("{id:int}/comments")]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsForPost([FromRoute] int id)
    {
        await postRepo.GetSingleAsync(id); // throws NotFound if the post does not exist

        List<CommentDto> comments = await commentRepo.GetMany()
            .Where(c => c.PostId == id)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                Body = c.Body,
                UserId = c.UserId,
                PostId = c.PostId
            })
            .ToListAsync();

        return Ok(comments);
    }

    // DELETE /posts/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePost([FromRoute] int id)
    {
        await postRepo.DeleteAsync(id);
        return NoContent();
    }

    private static PostDto ToDto(Post post)
    {
        return new PostDto
        {
            Id = post.Id,
            Title = post.Title,
            Body = post.Body,
            UserId = post.UserId
        };
    }
}
