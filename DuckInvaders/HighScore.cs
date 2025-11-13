using System;

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DuckInvaders;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DuckInvaders
{
    public class HighScore

    {
        private SpriteFont _font;
        private static readonly string filePath = "highscores.json";
        private static List<Score> HighScores { get; set; } = new List<Score>();
        public HighScore(SpriteFont font)
        {
            _font = font;
            Deserialize(filePath);
        }
        public static void PrintHighScores()
        {
            HighScores = HighScores.OrderByDescending(s => s.PlayerScore).ToList();
        }
        public static void Serialize()
        {
            string json = JsonSerializer.Serialize(HighScores, new JsonSerializerOptions { WriteIndented = true});
            File.WriteAllText(filePath, json);
        }
        public static void Deserialize(string path)
        {
            if (!File.Exists(filePath))
            {
                HighScores = new List<Score>{};
                return;
            }
            string json = File.ReadAllText(filePath);
            HighScores = JsonSerializer.Deserialize<List<Score>>(json) ?? new List<Score>();
        }
        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Begin();
            Vector2 position = new Vector2(200, 100);
            foreach (var score in HighScores)
            {
                string scoreText = $"{score.PlayerName}: {score.PlayerScore}";
                _spriteBatch.DrawString(_font, scoreText, position, Color.White);
                position.Y += 40;
            }
            _spriteBatch.End();
        }
    }
}
