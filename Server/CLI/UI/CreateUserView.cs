using Entities;
using RepositoryContracts;

namespace CLI.UI;

public class CreateUserView
{
    private readonly IUserRepository userRepository;

    public CreateUserView(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public async Task ShowAsync()
    {
        Console.WriteLine("--- Create user ---");
        string userName = ConsoleInput.ReadString("User name: ");

        bool taken = userRepository.GetMany()
            .Any(u => u.UserName.ToLower() == userName.ToLower());
        if (taken)
        {
            Console.WriteLine($"User name '{userName}' is already taken.");
            return;
        }

        string password = ConsoleInput.ReadString("Password: ");

        User created = await userRepository.AddAsync(new User(userName, password));
        Console.WriteLine($"User created with id {created.Id}.");
    }
}
