using RepositoryContracts;

namespace CLI.UI;

public class CliApp
{
    private readonly CreateUserView createUserView;
    private readonly ListUsersView listUsersView;
    private readonly CreatePostView createPostView;
    private readonly ListPostsView listPostsView;
    private readonly SinglePostView singlePostView;
    private readonly AddCommentView addCommentView;

    public CliApp(
        IUserRepository userRepository,
        IPostRepository postRepository,
        ICommentRepository commentRepository)
    {
        createUserView = new CreateUserView(userRepository);
        listUsersView = new ListUsersView(userRepository);
        createPostView = new CreatePostView(postRepository, userRepository);
        listPostsView = new ListPostsView(postRepository);
        singlePostView = new SinglePostView(postRepository, userRepository, commentRepository);
        addCommentView = new AddCommentView(commentRepository, postRepository, userRepository);
    }

    public async Task StartAsync()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("===== FORUM =====");
            Console.WriteLine("1) Create user");
            Console.WriteLine("2) List users");
            Console.WriteLine("3) Create post");
            Console.WriteLine("4) List posts");
            Console.WriteLine("5) View post");
            Console.WriteLine("6) Add comment to post");
            Console.WriteLine("0) Exit");

            int choice = ConsoleInput.ReadInt("> ");
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case 1: await createUserView.ShowAsync(); break;
                    case 2: await listUsersView.ShowAsync(); break;
                    case 3: await createPostView.ShowAsync(); break;
                    case 4: await listPostsView.ShowAsync(); break;
                    case 5: await singlePostView.ShowAsync(); break;
                    case 6: await addCommentView.ShowAsync(); break;
                    case 0: running = false; break;
                    default: Console.WriteLine("Unknown option."); break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }

        Console.WriteLine("Bye!");
    }
}
