using Entities;
using Microsoft.EntityFrameworkCore;

namespace EfcRepositories;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={FindDatabasePath()}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();

        // Initial data, inserted by the migration
        modelBuilder.Entity<User>().HasData(
            new User("alice", "password1") { Id = 1 },
            new User("bob", "password2") { Id = 2 },
            new User("charlie", "password3") { Id = 3 });

        modelBuilder.Entity<Post>().HasData(
            new Post("Welcome", "Welcome to the forum!", 1) { Id = 1 },
            new Post("Favorite language?", "What is your favorite programming language?", 2) { Id = 2 },
            new Post("C# tips", "Share your best C# tips here.", 3) { Id = 3 });

        modelBuilder.Entity<Comment>().HasData(
            new Comment("Thanks for having me!", 2, 1) { Id = 1 },
            new Comment("I like C#.", 1, 2) { Id = 2 },
            new Comment("Use LINQ more.", 3, 3) { Id = 3 });
    }

    // Walks up from the current folder to the solution folder, so everybody
    // (dotnet ef, dotnet run, Rider) uses the same database file.
    private static string FindDatabasePath()
    {
        DirectoryInfo? dir = new(Directory.GetCurrentDirectory());
        while (dir != null && !dir.GetFiles("*.sln").Any())
        {
            dir = dir.Parent;
        }

        return dir == null
            ? "app.db"
            : Path.Combine(dir.FullName, "Server", "EfcRepositories", "app.db");
    }
}
