using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers
{
   public class QuestController : Controller
    {
        private void UpdateStreak(Player player)
        {   
            var today = DateTime.Today;

            if (player.LastQuestCompletedDate?.Date == today)
            {
                return;
            }

            if (player.LastQuestCompletedDate?.Date == today.AddDays(-1))
            {
                player.CurrentStreak++;
            }

            else
            {
                player.CurrentStreak = 1;
            }

            player.LastQuestCompletedDate = today;
        }
    }
}
