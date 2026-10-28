using BasicStudyPet.Data;
using BasicStudyPet.Models;
using BasicStudyPet.Enums;
using Microsoft.EntityFrameworkCore;

public static class DbSeeder
{
    public static async Task SeedAsync(StudyPetDbContext db)
    {

        if (!await db.ModuleTasks.AnyAsync())
        {
            db.ModuleTasks.AddRange(
                new ModuleTask
                {
                    ModuleId = 1,
                    DifficultyId = 2,
                    Question = "What is the '.gitignore' file used for"
                }
            );
            await db.SaveChangesAsync();
        }


        if (!await db.TaskOptions.AnyAsync())
        {
            var option1 = new TaskOption
            {
                ModuleTaskId = 1,
                Text = "A file that defines which folders and files that should be excluded from git version control",
                IsCorrect = true,
            };

            var option2 = new TaskOption
            {
                ModuleTaskId = 1,
                Text = "Used to set secret environment variables that other contributors should not see",
                IsCorrect = false,
            };

            var option3 = new TaskOption
            {
                ModuleTaskId = 1,
                Text = "It defines the files that will be deleted from your computer when the program runs",
                IsCorrect = false,
            };

            var option4 = new TaskOption
            {
                ModuleTaskId = 1,
                Text = "It is a Git config file that defines which users to ignore",
                IsCorrect = false,
            };

            db.TaskOptions.AddRange(option1, option2, option3, option4);
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            var nicknames = new[] { "Calypso", "Poseidon", "Zeus", "Hera", "Athena", "Apollo", "Artemis", "Hermes", "Ares", "Demeter", "Dionysus" };
            var petNames = new[] { "Tortellini", "Tagliatelle", "Fusilli", "Penne", "Ravioli", "Farfalle", "Rigatoni", "Gnocchi", "Linguine", "Orzo", "Macaroni" };
            var random = new Random(42);

            var users = nicknames.Select((nickname, i) => new User
            {
                Email = $"example{i + 1}@example.com",
                PasswordHash = "example",
                Nickname = nickname,
                Role = Role.User,
                Wallet = random.Next(0, 1000),
                Pet = new Pet
                {
                    Name = petNames[i % petNames.Length],
                    WeightGrams = random.Next(1000, 12000),
                }
            });

            db.Users.AddRange(users);
            await db.SaveChangesAsync();
        }

        if (!await db.Quests.AnyAsync())
        {
            var Quests = new Quest[]
            {
                new() {
                    Name = "First Steps",
                    IconUrl = "images/quest-1.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.CompleteModules,
                    TargetValue = 1,
                    IsActive = false

                },
                new()
                {
                    Name = "Hungry Pet",
                    IconUrl = "images/quest-2.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.FeedCount,
                    TargetValue = 2,
                    IsActive = false
                    
                },

                new()
                {
                    Name = "Top Student",
                    IconUrl = "images/quest-3.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.CompleteTasks,
                    TargetValue = 1,
                    IsActive = false
                },

                new()
                {
                    Name = "Thunderbolt",
                    IconUrl = "images/quest-4.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.FirstTryCorrect,
                    TargetValue = 3,
                    IsActive = false
                },

                new()
                {
                    Name = "Richy Rich",
                    IconUrl = "images/quest-5.webp",
                    CoinsGranted = 30,
                    QuestType = QuestType.CoinsEarned,
                    TargetValue = 100,
                    IsActive = false
                },

                new()
                {
                    Name = "Prize Winner",
                    IconUrl = "images/quest-6.webp",
                    CoinsGranted = 20,
                    QuestType = QuestType.AchievementEarned,
                    TargetValue = 1,
                    IsActive = false
                },

                new()
                {
                    Name = "Star Student",
                    IconUrl = "images/quest-7.webp",
                    CoinsGranted = 30,
                    QuestType = QuestType.CompleteModules,
                    TargetValue = 2,
                    IsActive = false
                },

                new()
                {
                    Name = "Achievement Hunter",
                    IconUrl = "images/quest-8.webp",
                    CoinsGranted = 50,
                    QuestType = QuestType.AchievementEarned,
                    TargetValue = 2,
                    IsActive = false
                },

                new()
                {
                    Name = "Fat Cat",
                    IconUrl = "images/quest-9.webp",
                    CoinsGranted = 40,
                    QuestType = QuestType.FeedCount,
                    TargetValue = 10,
                    IsActive = false
                }
            };

            db.Quests.AddRange(Quests);
            await db.SaveChangesAsync();
            
        }

    }
}