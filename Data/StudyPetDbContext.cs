using Microsoft.EntityFrameworkCore;
using BasicStudyPet.Models;

namespace BasicStudyPet.Data;

public class StudyPetDbContext : DbContext
{
    public StudyPetDbContext(DbContextOptions<StudyPetDbContext> options) : base(options) { }

    /* DbSet<User> Users => Set<User>();
    DbSet<Progress> Progress => Set<Progress>();
    DbSet<Pet> Pet => Set<Pet>();
    DbSet<Modules> Modules => Set<Modules>();
    DbSet<Tasks> Tasks => Set<Tasks>();
    DbSet<Difficulty> Difficulty => Set<Difficulty>(); */

    //Do we need to double-check on cascade deletion? 


}


