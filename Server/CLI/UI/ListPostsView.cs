using Entities;
using RepositoryContracts;

namespace CLI.UI;

public class ListPostsView
{
    private readonly IPostRepository postRepository;

    public ListPostsView(IPostRepository postRepository)
    {
        this.postRepository = postRepository;
    }

    public Task ShowAsync()
    {
        Console.WriteLine("--- Posts ---");
        List<Post> posts = postRepository.GetMany().ToList();

        if (posts.Count == 0)
        {
            Console.WriteLine("No posts yet.");
        }

        foreach (Post post in posts)
        {
            Console.WriteLine($"[{post.Id}] {post.Title}");
        }

        return Task.CompletedTask;
    }
}
