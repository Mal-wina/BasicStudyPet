using BasicStudyPet.Enums;
namespace BasicStudyPet.Models

{
    public class User
    {

        public int Id { get; set; }
        public string Nickname { get; set; } = "";
        public Role Role { get; set; } = Role.USER;

        public int Wallet { get; set; } = 0;

        public DateTime? time_of_last_completed_task { get; set; }

        public Pet? UserPet { get; set; }

        //Each module has its own progress for each user, so we need a list of progress for each user
        public List<Progress> AllProgress { get; set; } = [];
    }
}




