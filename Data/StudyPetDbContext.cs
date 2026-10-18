using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BasicStudyPet.Models;

namespace BasicStudyPet.Data;

public class StudyPetDbContext : DbContext
{
    public StudyPetDbContext(DbContextOptions<StudyPetDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       
        modelBuilder.Entity<Progress>().HasKey(p => new { p.ModuleId, p.UserId });

        modelBuilder.Entity<Difficulty>().HasData(
            new Difficulty { Id = 1, DifficultyLevel = 1, CoinsGranted = 10 },
            new Difficulty { Id = 2, DifficultyLevel = 2, CoinsGranted = 20 },
            new Difficulty { Id = 3, DifficultyLevel = 3, CoinsGranted = 30 }
        );

        modelBuilder.Entity<Module>().HasData(
            new Module { Id = 1, Name = "Frequently Asked Questions" },
            new Module { Id = 2, Name = "Introduction" },
            new Module { Id = 3, Name = "Model View Controller (MVC)" },
            new Module { Id = 4, Name = "MVC continued" },
            new Module { Id = 5, Name = "Database and Entity Framework" },
            new Module { Id = 6, Name = "Entity Framework continued" },
            new Module { Id = 7, Name = "Error handling, logging forms, and input validation" },
            new Module { Id = 8, Name = "Accessibility and Usability" },
            new Module { Id = 9, Name = "How to work with AI" },
            new Module { Id = 10, Name = "React building components" },
            new Module { Id = 11, Name = "React with HTTP GET and conditional rendering" },
            new Module { Id = 12, Name = "React with HTTP POST, PUT and DELETE" }
        );

        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudyPetDbContext).Assembly);
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<DailyQuest> DailyQuests => Set<DailyQuest>();
    public DbSet<Quest> Quests => Set<Quest>();
    public DbSet<FeedingLog> FeedingLog => Set<FeedingLog>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<ModuleTask> ModuleTasks => Set<ModuleTask>();
    public DbSet<Difficulty> Difficulties => Set<Difficulty>();
    public DbSet<Achievement> Achievements => Set<Achievement>();
    public DbSet<UserAchievement> UserAchievements => Set<UserAchievement>();
    public DbSet<TaskOption> TaskOptions => Set<TaskOption>();
    public DbSet<UserQuest> UserQuests => Set<UserQuest>();
    public DbSet<TaskAttemptLog> TaskAttemptLog => Set<TaskAttemptLog>();

}

