using Entities;
using RepositoryContracts;

namespace CLI.UI;

public class ListUsersView
{
    private readonly IUserRepository userRepository;

    public ListUsersView(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public Task ShowAsync()
    {
        Console.WriteLine("--- Users ---");
        string filter = ConsoleInput.ReadOptionalString("User name contains (leave empty for all): ");

        List<User> users = userRepository.GetMany()
            .Where(u => filter == "" || u.UserName.ToLower().Contains(filter.ToLower()))
            .ToList();

        if (users.Count == 0)
        {
            Console.WriteLine("No users found.");
        }

        foreach (User user in users)
        {
            Console.WriteLine($"[{user.Id}] {user.UserName}");
        }

        return Task.CompletedTask;
    }
}
