using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DailyQuestConfiguration : IEntityTypeConfiguration<DailyQuest>
{
    public void Configure(EntityTypeBuilder<DailyQuest> d)
    {

    }
}