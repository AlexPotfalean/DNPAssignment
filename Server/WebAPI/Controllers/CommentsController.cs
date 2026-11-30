using ApiContracts;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentRepository commentRepo;
    private readonly IPostRepository postRepo;
    private readonly IUserRepository userRepo;

    public CommentsController(
        ICommentRepository commentRepo,
        IPostRepository postRepo,
        IUserRepository userRepo)
    {
        this.commentRepo = commentRepo;
        this.postRepo = postRepo;
        this.userRepo = userRepo;
    }

    // POST /comments
    [HttpPost]
    public async Task<ActionResult<CommentDto>> AddComment([FromBody] CreateCommentDto request)
    {
        if (!await postRepo.GetMany().AnyAsync(p => p.Id == request.PostId))
        {
            return BadRequest($"Post with id {request.PostId} does not exist.");
        }

        if (!await userRepo.GetMany().AnyAsync(u => u.Id == request.UserId))
        {
            return BadRequest($"User with id {request.UserId} does not exist.");
        }

        Comment created = await commentRepo.AddAsync(
            new Comment(request.Body, request.UserId, request.PostId));
        CommentDto dto = ToDto(created);
        return Created($"/comments/{dto.Id}", dto);
    }

    // PUT /comments/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateComment([FromRoute] int id, [FromBody] UpdateCommentDto request)
    {
        Comment existing = await commentRepo.GetSingleAsync(id);
        existing.Body = request.Body;
        await commentRepo.UpdateAsync(existing);
        return NoContent();
    }

    // GET /comments/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommentDto>> GetComment([FromRoute] int id)
    {
        Comment comment = await commentRepo.GetSingleAsync(id);
        return Ok(ToDto(comment));
    }

    // GET /comments?userId=1&userName=ali&postId=2
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetComments(
        [FromQuery] int? userId = null,
        [FromQuery] string? userName = null,
        [FromQuery] int? postId = null)
    {
        IQueryable<Comment> query = commentRepo.GetMany();

        if (userId is not null)
        {
            query = query.Where(c => c.UserId == userId);
        }

        if (postId is not null)
        {
            query = query.Where(c => c.PostId == postId);
        }

        if (!string.IsNullOrWhiteSpace(userName))
        {
            query = query.Where(c => c.User.UserName.ToLower().Contains(userName.ToLower()));
        }

        List<CommentDto> comments = await query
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

    // DELETE /comments/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteComment([FromRoute] int id)
    {
        await commentRepo.DeleteAsync(id);
        return NoContent();
    }

    private static CommentDto ToDto(Comment comment)
    {
        return new CommentDto
        {
            Id = comment.Id,
            Body = comment.Body,
            UserId = comment.UserId,
            PostId = comment.PostId
        };
    }
}
