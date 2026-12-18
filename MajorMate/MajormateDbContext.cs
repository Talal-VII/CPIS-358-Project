using Microsoft.EntityFrameworkCore;

namespace MajorMate.Models;

public class MajorMateDbContext(DbContextOptions<MajorMateDbContext> options)
    : DbContext(options)
{
    public DbSet<Major> Majors => Set<Major>();
    public DbSet<User> Users => Set<User>();
    public DbSet<University> Universities => Set<University>();
    public DbSet<MajorUniversity> MajorUniversities => Set<MajorUniversity>();
}

public class Major
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";         // short name like CS
    public string Description { get; set; } = "";  // short text for the Majors page
    public string Overview { get; set; } = "";     // long text for the details page
    public string Years { get; set; } = "";

    // these are lists, every line is one item
    public string Subjects { get; set; } = "";
    public string SkillsNeeded { get; set; } = "";
    public string SkillsGained { get; set; } = "";
    public string Careers { get; set; } = "";

    public string GoodFit { get; set; } = "";
    public string BadFit { get; set; } = "";
    public string EmploymentRate { get; set; } = "";
    public string AverageSalary { get; set; } = "";
}

public class University
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
    public string Type { get; set; } = "";         // Public or Private
    public string Language { get; set; } = "";
    public string Admission { get; set; } = "";
    public string Fees { get; set; } = "";
    public string Support { get; set; } = "";
    public string JobResults { get; set; } = "";
    public string Website { get; set; } = "";
}

// connects a major with a university that offers it
public class MajorUniversity
{
    public int Id { get; set; }
    public int MajorId { get; set; }
    public Major? Major { get; set; }
    public int UniversityId { get; set; }
    public University? University { get; set; }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsAdmin { get; set; }
}
