using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuckInvaders
{
    public class HighScore
    {
        private static List<Score> HighScores { get; set; } = new List<Score>();

        public static void PrintHighScores()
        {
            HighScores = HighScores.OrderByDescending(s => s.PlayerScore).ToList();
        }
        public static void Serialize()
        {
            //TODO: Logik för att spara high scores till en fil
        }
        public static void Deserialize()
        {
            //TODO: Logik för att läsa high scores från en fil
        }
    }
}
