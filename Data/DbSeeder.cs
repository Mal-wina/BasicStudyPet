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

    }
}