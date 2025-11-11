using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuckInvaders
{
    public class Score
    {
        private int PlayerScore { get; set; } = 0;
        private string PlayerName { get; set; }
        public Score(string playerName, int playerScore)
        {
            PlayerName = playerName;
            PlayerScore = playerScore;
        }
    }
}
