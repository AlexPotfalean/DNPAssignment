namespace ApiContracts;

public class PostDto
{
    public required int Id { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    public required int UserId { get; set; }

    // Only filled in when the client asks for them
    public UserDto? Author { get; set; }
    public List<CommentDto> Comments { get; set; } = new();
}
