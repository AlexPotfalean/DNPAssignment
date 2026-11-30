using Entities;
using RepositoryContracts;

namespace CLI.UI;

public class CreatePostView
{
    private readonly IPostRepository postRepository;
    private readonly IUserRepository userRepository;

    public CreatePostView(IPostRepository postRepository, IUserRepository userRepository)
    {
        this.postRepository = postRepository;
        this.userRepository = userRepository;
    }

    public async Task ShowAsync()
    {
        Console.WriteLine("--- Create post ---");
        int userId = ConsoleInput.ReadInt("Your user id: ");

        if (!userRepository.GetMany().Any(u => u.Id == userId))
        {
            Console.WriteLine($"No user with id {userId}.");
            return;
        }

        string title = ConsoleInput.ReadString("Title: ");
        string body = ConsoleInput.ReadString("Body: ");

        Post created = await postRepository.AddAsync(new Post(title, body, userId));
        Console.WriteLine($"Post created with id {created.Id}.");
    }
}
