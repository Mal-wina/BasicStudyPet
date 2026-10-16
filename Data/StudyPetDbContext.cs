using Microsoft.EntityFrameworkCore;
using BasicStudyPet.Models;

namespace BasicStudyPet.Data;

public class StudyPetDbContext : DbContext
{
    public StudyPetDbContext(DbContextOptions<StudyPetDbContext> options) : base(options)
    {
        Database.EnsureCreated(); //We use this before we setup migrations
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
            new Module { Id = 1, CoinsGranted = 50 },
            new Module { Id = 2, CoinsGranted = 50 },
            new Module { Id = 3, CoinsGranted = 50 },
            new Module { Id = 4, CoinsGranted = 50 },
            new Module { Id = 5, CoinsGranted = 50 },
            new Module { Id = 6, CoinsGranted = 50 },
            new Module { Id = 7, CoinsGranted = 50 },
            new Module { Id = 8, CoinsGranted = 50 },
            new Module { Id = 9, CoinsGranted = 50 },
            new Module { Id = 10, CoinsGranted = 50 },
            new Module { Id = 11, CoinsGranted = 50 },
            new Module { Id = 12, CoinsGranted = 50 }
        );

        modelBuilder.Entity<TaskItem>().HasData(

        );
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<DailyQuest> DailyQuests => Set<DailyQuest>();
    public DbSet<Quest> Quests => Set<Quest>();
    public DbSet<FeedingLog> FeedingLog => Set<FeedingLog>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<ModuleTask> Tasks => Set<ModuleTask>();
    public DbSet<Difficulty> Difficulties => Set<Difficulty>();
    public DbSet<Achievement> Achievements => Set<Achievement>();
    public DbSet<UserAchievement> UserAchievements => Set<UserAchievement>();
    public DbSet<TaskOption> TaskOptions => Set<TaskOption>();
    public DbSet<UserQuest> UserQuests => Set<UserQuest>();
    public DbSet<TaskAttemptLog> TaskAttemptLog => Set<TaskAttemptLog>();

}

//Do we need to double-check on cascade deletion? 


