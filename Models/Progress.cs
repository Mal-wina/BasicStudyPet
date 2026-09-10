namespace BasicStudyPet.Models
{
    public class Progress
    {
        public int module_id { get; set; }
        public int user_id { get; set; }
        public int progress { get; set; }
        public DateTime? completed_at { get; set; }

    }
}