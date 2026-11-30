using Entities;
using RepositoryContracts;

namespace CLI.UI;

public class AddCommentView
{
    private readonly ICommentRepository commentRepository;
    private readonly IPostRepository postRepository;
    private readonly IUserRepository userRepository;

    public AddCommentView(
        ICommentRepository commentRepository,
        IPostRepository postRepository,
        IUserRepository userRepository)
    {
        this.commentRepository = commentRepository;
        this.postRepository = postRepository;
        this.userRepository = userRepository;
    }

    public async Task ShowAsync()
    {
        Console.WriteLine("--- Add comment ---");
        int postId = ConsoleInput.ReadInt("Post id: ");
        if (!postRepository.GetMany().Any(p => p.Id == postId))
        {
            Console.WriteLine($"No post with id {postId}.");
            return;
        }

        int userId = ConsoleInput.ReadInt("Your user id: ");
        if (!userRepository.GetMany().Any(u => u.Id == userId))
        {
            Console.WriteLine($"No user with id {userId}.");
            return;
        }

        string body = ConsoleInput.ReadString("Comment: ");

        Comment created = await commentRepository.AddAsync(new Comment(body, userId, postId));
        Console.WriteLine($"Comment created with id {created.Id}.");
    }
}
