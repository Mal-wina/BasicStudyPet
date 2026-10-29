using BasicStudyPet.Controllers;
using Microsoft.AspNetCore.Identity;

namespace BasicStudyPet.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<IdentityUser> users,
        RoleManager<IdentityRole> roles,
        StudyPetDbContext db
        )
    {
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roles.RoleExistsAsync(role))
                await EnsureSucceeded(roles.CreateAsync(new IdentityRole(role)));
        }

        foreach (var account in new[]
        {
            (Email: "admin@gmail.com", Password: "Admin@123", Role: "Admin"),
            (Email: "user@gmail.com", Password: "User@123", Role: "User")
        })
        {
            var user = await users.FindByEmailAsync(account.Email);

            if (user is null)
            {
                user = new IdentityUser
                {
                    UserName = account.Email,
                    Email = account.Email,
                    EmailConfirmed = true
                };

                await EnsureSucceeded(users.CreateAsync(user, account.Password));
            }

            if (!await users.IsInRoleAsync(user, account.Role))
                await EnsureSucceeded(users.AddToRoleAsync(user, account.Role));
        
            var studyPetUser = db.Users
            .FirstOrDefault(u => u.Email == account.Email);

            if(studyPetUser == null)
            {
                studyPetUser = new Models.User
            {
                Email = account.Email,
                Nickname = account.Role == "Admin" ? "Admin" : "User",
                ProfilePicture = "profile-picture-1.webp"
            };
                db.Users.Add(studyPetUser);
            }
            else 
            {
                studyPetUser.Nickname = 
                    account.Role == "Admin" ? "Admin" : "User";

                studyPetUser.ProfilePicture = "profile-picture-1.webp";
            }
                await db.SaveChangesAsync();
        }
    }
    private static async Task EnsureSucceeded(Task<IdentityResult> resultTask)
    {
        var result = await resultTask;
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(error => error.Description)));
    }
}