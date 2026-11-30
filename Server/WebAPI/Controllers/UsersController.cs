using ApiContracts;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository userRepo;

    public UsersController(IUserRepository userRepo)
    {
        this.userRepo = userRepo;
    }

    // POST /users
    [HttpPost]
    public async Task<ActionResult<UserDto>> AddUser([FromBody] CreateUserDto request)
    {
        if (await UserNameIsTakenAsync(request.UserName))
        {
            return BadRequest($"User name '{request.UserName}' is already taken.");
        }

        User created = await userRepo.AddAsync(new User(request.UserName, request.Password));
        UserDto dto = ToDto(created);
        return Created($"/users/{dto.Id}", dto);
    }

    // PUT /users/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser([FromRoute] int id, [FromBody] UpdateUserDto request)
    {
        User existing = await userRepo.GetSingleAsync(id);

        if (await UserNameIsTakenAsync(request.UserName, id))
        {
            return BadRequest($"User name '{request.UserName}' is already taken.");
        }

        existing.UserName = request.UserName;
        existing.Password = request.Password;
        await userRepo.UpdateAsync(existing);
        return NoContent();
    }

    // GET /users/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetUser([FromRoute] int id)
    {
        User user = await userRepo.GetSingleAsync(id);
        return Ok(ToDto(user));
    }

    // GET /users?userNameContains=ali
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers([FromQuery] string? userNameContains = null)
    {
        List<UserDto> users = await userRepo.GetMany()
            .Where(u => userNameContains == null ||
                        u.UserName.ToLower().Contains(userNameContains.ToLower()))
            .Select(u => new UserDto { Id = u.Id, UserName = u.UserName })
            .ToListAsync();

        return Ok(users);
    }

    // DELETE /users/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser([FromRoute] int id)
    {
        await userRepo.DeleteAsync(id);
        return NoContent();
    }

    private async Task<bool> UserNameIsTakenAsync(string userName, int ignoreUserId = 0)
    {
        return await userRepo.GetMany().AnyAsync(u =>
            u.UserName.ToLower() == userName.ToLower() && u.Id != ignoreUserId);
    }

    private static UserDto ToDto(User user)
    {
        return new UserDto { Id = user.Id, UserName = user.UserName };
    }
}
