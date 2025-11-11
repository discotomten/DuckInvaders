using System;

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DuckInvaders
{
    public class HighScore

    {
         
        private static readonly string filePath = "highscores.json";
        private static List<Score> HighScores { get; set; } = new List<Score>();

        public static void PrintHighScores()
        {
            HighScores = HighScores.OrderByDescending(s => s.PlayerScore).ToList();
        }
        public static void Serialize()
        {
            string json = JsonSerializer.Serialize(HighScores, new JsonSerializerOptions { WriteIndented = true});
            File.WriteAllText(filePath, json);

            //TODO: Logik för att spara high scores till en fil
        }
        public static void Deserialize()
        {
            if (!File.Exists(filePath))
            {
                HighScores = new List<Score>{};
                return;
            }
            string json = File.ReadAllText(filePath);
            HighScores = JsonSerializer.Deserialize<List<Score>>(json) ?? new List<Score>();

            //TODO: Logik för att läsa high scores från en fil
        }
    }
}
