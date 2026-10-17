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
            var user = new User
            {
                Email = "example1@example.com",
                PasswordHash = "example",
                Nickname = "Calypso",
                Role = Role.User,
                Wallet = 30,
                Pet = new Pet
                {
                    Name = "Tortellini",
                    WeightGrams = 4300,
                }
            };

            var user2 = new User
            {
                Email = "example2@example.com",
                PasswordHash = "example",
                Nickname = "Poseidon",
                Role = Role.User,
                Wallet = 25,
                Pet = new Pet
                {
                    Name = "Tagliatelle",
                    WeightGrams = 2300,
                }
            };

            var user3 = new User
            {
                Email = "example3@example.com",
                PasswordHash = "example",
                Nickname = "Zeus",
                Role = Role.User,
                Wallet = 930,
                Pet = new Pet
                {
                    Name = "Fusilli",
                    WeightGrams = 10200,
                }
            };


            db.Users.AddRange(user, user2, user3);
            await db.SaveChangesAsync();
        }


    }
}