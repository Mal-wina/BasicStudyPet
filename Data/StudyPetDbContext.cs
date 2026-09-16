using Microsoft.EntityFrameworkCore;
using BasicStudyPet.Models;

namespace BasicStudyPet.Data;

public class StudyPetDbContext : DbContext
{
    public StudyPetDbContext(DbContextOptions<StudyPetDbContext> options) : base(options)
    {
        Database.EnsureCreated(); //We use this before we setup migrations
    }


    /*public DbSet<Pet> Pet => Set<Pet>();
    /* public DbSet<User> Users => Set<User>();
    public DbSet<Progress> Progress => Set<Progress>();
    public DbSet<Modules> Modules => Set<Modules>();
    public DbSet<Tasks> Tasks => Set<Tasks>();
    public DbSet<Difficulty> Difficulty => Set<Difficulty>(); */

    //Do we need to double-check on cascade deletion? 


}


