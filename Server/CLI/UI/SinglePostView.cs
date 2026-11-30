using Entities;
using RepositoryContracts;

namespace CLI.UI;

public class SinglePostView
{
    private readonly IPostRepository postRepository;
    private readonly IUserRepository userRepository;
    private readonly ICommentRepository commentRepository;

    public SinglePostView(
        IPostRepository postRepository,
        IUserRepository userRepository,
        ICommentRepository commentRepository)
    {
        this.postRepository = postRepository;
        this.userRepository = userRepository;
        this.commentRepository = commentRepository;
    }

    public async Task ShowAsync()
    {
        Console.WriteLine("--- View post ---");
        int postId = ConsoleInput.ReadInt("Post id: ");

        Post post = await postRepository.GetSingleAsync(postId);
        string author = await GetUserNameAsync(post.UserId);

        Console.WriteLine();
        Console.WriteLine($"{post.Title}  (by {author})");
        Console.WriteLine(post.Body);
        Console.WriteLine();
        Console.WriteLine("Comments:");

        List<Comment> comments = commentRepository.GetMany()
            .Where(c => c.PostId == postId)
            .ToList();

        if (comments.Count == 0)
        {
            Console.WriteLine("  (no comments)");
        }

        foreach (Comment comment in comments)
        {
            string commenter = await GetUserNameAsync(comment.UserId);
            Console.WriteLine($"  - {commenter}: {comment.Body}");
        }
    }

    private async Task<string> GetUserNameAsync(int userId)
    {
        try
        {
            User user = await userRepository.GetSingleAsync(userId);
            return user.UserName;
        }
        catch (NotFoundException)
        {
            return "unknown user";
        }
    }
}
