using ApiContracts;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace WebAPI.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository userRepo;

    public AuthController(IUserRepository userRepo)
    {
        this.userRepo = userRepo;
    }

    // POST /auth/login
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login([FromBody] LoginRequest request)
    {
        User? user = await userRepo.GetMany()
            .SingleOrDefaultAsync(u => u.UserName.ToLower() == request.UserName.ToLower());

        if (user is null)
        {
            return Unauthorized("Unknown user name.");
        }

        if (user.Password != request.Password)
        {
            return Unauthorized("Wrong password.");
        }

        // Never send the password back
        return Ok(new UserDto { Id = user.Id, UserName = user.UserName });
    }
}
