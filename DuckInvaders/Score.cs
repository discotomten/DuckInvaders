using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuckInvaders
{
    public class Score
    {
        public int PlayerScore { get; private set; } = 0;
        public string PlayerName { get; private set; }
        public Score(string playerName, int playerScore)
        {
            PlayerName = playerName;
            PlayerScore = playerScore;
        }
    }
}
