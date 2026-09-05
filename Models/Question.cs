namespace BasicStudyPet.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int QuestId { get; set; }
        public string Text { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";
    }
}