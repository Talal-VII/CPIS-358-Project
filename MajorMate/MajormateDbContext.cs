using Microsoft.EntityFrameworkCore;

namespace MajorMate.Models;

public class MajorMateDbContext(DbContextOptions<MajorMateDbContext> options)
    : DbContext(options)
{
    public DbSet<Major> Majors => Set<Major>();
    public DbSet<User> Users => Set<User>();
}

public class Major
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

