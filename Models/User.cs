using BasicStudyPet.Enums;

namespace BasicStudyPet.Models
{
    public class User
    {

        public int Id { get; set; }
        public string Nickname { get; set; } = "";
        public Role Role { get; set; } = Role.User;
        
        public int Wallet { get; set; } = 0;

        public DateTime? time_of_last_completed_task { get; set; } 
    }
}




