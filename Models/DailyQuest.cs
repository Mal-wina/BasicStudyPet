namespace BasicStudyPet.Models;


public class DailyQuest
{
    public int Id { get; set; }
    public int QuestId { get; set; }
    public DateOnly? Date { get; set; }


    List<UserQuest> UserQuests { get; set; } = [];


}