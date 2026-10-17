using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> u)
    {

        u.ToTable("users", t =>
        {
            t.HasCheckConstraint("ck_user_walletNonNegative", "\"Wallet\" >= 0");
            t.HasCheckConstraint("ck_user_streakValid", "\"Streak\" >= 0 AND \"LongestStreak\" >= \"Streak\"");

        });

        u.Property(x => x.Email).HasMaxLength(127).IsRequired();
        u.Property(x => x.Nickname).HasMaxLength(30).IsRequired();
        u.Property(x => x.PasswordHash).IsRequired();
        u.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);

        u.HasIndex(x => x.Nickname).IsUnique();
        u.HasIndex(x => x.Email).IsUnique();


    }
}