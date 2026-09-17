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

        );

        modelBuilder.Entity<Module>().HasData(

        );

        modelBuilder.Entity<Tasks>().HasData(

        );
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Progress> ProgressEntries => Set<Progress>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<Tasks> Tasks => Set<Tasks>();
    public DbSet<Difficulty> Difficulties => Set<Difficulty>();


}

//Do we need to double-check on cascade deletion? 


