using BasicStudyPet.Data;
using BasicStudyPet.Models;
using BasicStudyPet.Enums;
using Microsoft.EntityFrameworkCore;

public static class DbSeeder
{
    public static async Task SeedAsync(StudyPetDbContext db)
    {

        if (!await db.Modules.AnyAsync())
        {
            var module = new Module
            {
                CoinsGranted = 50,
                AllTasks = new List<Tasks>
                {
                    new Tasks
                    {
                        DifficultyId = 2,
                        Question = "What is the '.gitignore' file used for",
                        CorrectAnswer = "A file that defines which folders and files that should be excluded from git version control",
                        Option_1 = "It is a Git config file that defines which users to ignore",
                        Option_2 = "It defines the files that will be deleted from your computer when the program runs",
                        Option_3 = "Used to set secret environment variables that other contributors should not see",
                        Option_4 = "A file that defines which folders and files that should be excluded from git version control"
                    }
                }
            };

            db.Modules.Add(module);
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            var user = new User
            {
                Nickname = "Calypso",
                Role = Role.USER,
                Wallet = 30,
                time_of_last_completed_task = DateTime.Now,
                UserPet = new Pet
                {
                    Name = "Tortellini",
                    Weight = 4.3f,
                    IconUrl = "/images/pet-picture.png"
                }
            };

            var user2 = new User
            {
                Nickname = "Poseidon",
                Role = Role.USER,
                Wallet = 25,
                time_of_last_completed_task = DateTime.Now,
                UserPet = new Pet
                {
                    Name = "Tagliatelle",
                    Weight = 2.3f,
                    IconUrl = "/images/pet-picture.png"
                }
            };

            var user3 = new User
            {
                Nickname = "Zeus",
                Role = Role.USER,
                Wallet = 930,
                time_of_last_completed_task = DateTime.Now,
                UserPet = new Pet
                {
                    UserId = 3,
                    Name = "Fusilli",
                    Weight = 10.2f,
                    IconUrl = "/images/pet-picture.png"
                }
            };


            db.Users.AddRange(user, user2, user3);
            await db.SaveChangesAsync();
        }




    }
}