using BasicStudyPet.DAL;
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
                Nickname = nickname,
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

        if (!await db.Achievements.AnyAsync())
        {
            
        }

        if (!await db.Quests.AnyAsync())
        {
            var Quests = new Quest[]
            {
                new() {
                    Name = "First Steps",
                    Description = "Complete one module",
                    IconUrl = "images/quest-1.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.CompleteModules,
                    TargetValue = 1,
                    IsActive = true

                },
                new()
                {
                    Name = "Hungry Pet",
                    Description = "Feed your pet 2 times",
                    IconUrl = "images/quest-2.webp",
                    CoinsGranted = 20,
                    QuestType = QuestType.FeedCount,
                    TargetValue = 2,
                    IsActive = true
                    
                },

                new()
                {
                    Name = "Top Student",
                    Description = "Finish one task",
                    IconUrl = "images/quest-3.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.CompleteTasks,
                    TargetValue = 1,
                    IsActive = true
                },

                new()
                {
                    Name = "Thunderbolt",
                    Description = "Get 3 questions right on the first try",
                    IconUrl = "images/quest-4.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.FirstTryCorrect,
                    TargetValue = 3,
                    IsActive = true
                },

                new()
                {
                    Name = "Richy Rich",
                    Description = "Earn 100 coins",
                    IconUrl = "images/quest-5.webp",
                    CoinsGranted = 30,
                    QuestType = QuestType.CoinsEarned,
                    TargetValue = 100,
                    IsActive = true
                },

                new()
                {
                    Name = "Prize Winner",
                    Description = "Earn 150 coins",
                    IconUrl = "images/quest-6.webp",
                    CoinsGranted = 50,
                    QuestType = QuestType.CoinsEarned,
                    TargetValue = 150,
                    IsActive = true
                },

                new()
                {
                    Name = "Star Student",
                    Description = "Complete 2 modules",
                    IconUrl = "images/quest-7.webp",
                    CoinsGranted = 30,
                    QuestType = QuestType.CompleteModules,
                    TargetValue = 2,
                    IsActive = true
                },

                new()
                {
                    Name = "Munchies",
                    Description = "Feed your pet 3 times",
                    IconUrl = "images/quest-8.webp",
                    CoinsGranted = 20,
                    QuestType = QuestType.FeedCount,
                    TargetValue = 3,
                    IsActive = true
                },

                new()
                {
                    Name = "Fat Cat",
                    Description = "Feed your pet 10 times",
                    IconUrl = "images/quest-9.webp",
                    CoinsGranted = 40,
                    QuestType = QuestType.FeedCount,
                    TargetValue = 10,
                    IsActive = true
                }
            };

            db.Quests.AddRange(Quests);
            await db.SaveChangesAsync();
            
        }

        if (!await db.Achievements.AnyAsync())
        {
            var achievements = new Achievement[]
            {
                new()
                {
                    Name = "Snack time",
                    Description = "Feed your pet for the first time.",
                    AchievementType = AchievementType.FeedCount,
                    TargetValue = 1,
                    ImgUrl = "images/achievement-5.webp"
                },

                new()
                {
                    Name = "Well fed",
                    Description = "Feed your pet 5 times.",
                    AchievementType = AchievementType.FeedCount,
                    TargetValue = 5,
                    ImgUrl = "images/achievement-3.webp"
                },

                new()
                {
                    Name = "Starting to learn",
                    Description = "Answer your first task correctly",
                    AchievementType = AchievementType.TasksCompleted,
                    TargetValue = 1,
                    ImgUrl = "images/achievement-1.webp"
                },

                new()
                {
                    Name = "Quiz Master",
                    Description = "Answer 10 tasks correctly",
                    AchievementType = AchievementType.TasksCompleted,
                    TargetValue = 10,
                    ImgUrl = "images/achievement-7.webp"
                },

                new()
                {
                    Name = "Perfect Start",
                    Description = "Get 3 tasks right on the first try",
                    AchievementType = AchievementType.FirstTryCorrect,
                    TargetValue = 3,
                    ImgUrl = "images/achievement-2.webp"
                },

                new()
                {
                    Name = "Breaking the ice",
                    Description = "Complete your first module",
                    AchievementType = AchievementType.ModulesCompleted,
                    TargetValue = 1,
                    ImgUrl = "images/achievement-6.webp"
                },

                new()
                {
                    Name = "Getting chunky",
                    Description = "Grow your pet to 5000 grams",
                    AchievementType = AchievementType.PetWeight,
                    TargetValue = 5000,
                    ImgUrl = "images/achievement-5.webp"
                },

                new()
                {
                    Name = "On a roll",
                    Description = "Keep a 3-day study streak",
                    AchievementType = AchievementType.StreakDays,
                    TargetValue = 3,
                    ImgUrl = "images/achievement-8.webp"
                },

                new()
                {
                    Name = "Adventurer",
                    Description = "Claim your first quest reward",
                    AchievementType = AchievementType.QuestsClaimed,
                    TargetValue = 1,
                    ImgUrl = "images/achievement-9.webp"
                },

                new()
                {
                    Name = "Dedicated learner",
                    Description = "Complete 3 modules",
                    AchievementType = AchievementType.ModulesCompleted,
                    TargetValue = 4,
                    ImgUrl = "images/achievement-4.webp"
                }
            };

            db.Achievements.AddRange(achievements);
            await db.SaveChangesAsync();
        }    
    }
}