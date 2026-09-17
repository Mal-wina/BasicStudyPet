using BasicStudyPet.Data;
using BasicStudyPet.Models;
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
                Tasks = new List<StudyTask>
                {
                    new StudyTask
                    {
                        DifficultyId = 2,
                        Question = "What is the '.gitignore' file used for",
                        CorrectAnswer = "A file that defines which folders and files that should be excluded from git version control",
                        Option1 = "It is a Git config file that defines which users to ignore",
                        Option2 = "It defines the files that will be deleted from your computer when the program runs",
                        Option3 = "Used to set secret environment variables that other contributors should not see",
                        Option4 = "A file that defines which folders and files that should be excluded from git version control"
                    }
                }
            };

            db.Modules.Add(module);
            await db.SaveChangesAsync();

        }

        if (await db.Users.AnyAsync())
        {
            var user = new User { };
            var pet = new Pet { };


            db.Users.Add(user);
            db.Pets.Add(pet);

            await db.SaveChangesAsync();
        }




    }
}