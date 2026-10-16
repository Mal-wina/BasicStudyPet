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
        //modelBuilder.Entity<Progress>().HasKey(p => new { p.ModuleId, p.UserId });

        modelBuilder.Entity<Difficulty>().HasData(
            new Difficulty { Id = 1, DifficultyLevel = DifficultyLevel.Easy, CoinsGranted = 10 },
            new Difficulty { Id = 2, DifficultyLevel = DifficultyLevel.Medium, CoinsGranted = 20 },
            new Difficulty { Id = 3, DifficultyLevel = DifficultyLevel.Hard, CoinsGranted = 30 }
        );

        modelBuilder.Entity<Module>().HasData(
            new Module { Id = 1 },
            new Module { Id = 2 },
            new Module { Id = 3 },
            new Module { Id = 4 },
            new Module { Id = 5 },
            new Module { Id = 6 },
            new Module { Id = 7 },
            new Module { Id = 8 },
            new Module { Id = 9 },
            new Module { Id = 10 },
            new Module { Id = 11 },
            new Module { Id = 12 }
        );

        modelBuilder.Entity<ModuleTask>().HasData(

        );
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

