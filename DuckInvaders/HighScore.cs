using DuckInvaders;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.Direct2D1.Effects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Windows.Forms.Design.AxImporter;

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
            Deserialize();
        }
        public static void Serialize()
        {
            string json = JsonSerializer.Serialize(HighScores, new JsonSerializerOptions { WriteIndented = true});
            File.WriteAllText(filePath, json);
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
        }
        public void Draw(SpriteBatch _spriteBatch)
        {
            float scale = 0.5f;
            HighScores = HighScores.OrderByDescending(s => s.PlayerScore).Take(10).ToList();
            Vector2 position = new Vector2(200, 100);
            int number = 1;
            _spriteBatch.Draw(Game1.BackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            Texture2D rectTexture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
            rectTexture.SetData(new[] { Color.Gray });
            int menuWidth = HighScores.Max(s => s.PlayerName.Length);
            menuWidth += HighScores.Max(s => s.PlayerScore.ToString().Length);
            menuWidth += menuWidth * 40;
            int menuHeight = HighScores.Count * 50;
            Rectangle menuRect = new Rectangle(180, 80, menuWidth, menuHeight);
            _spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);
            foreach (var score in HighScores)
            {
                string scoreText = $"{number} - {score.PlayerName}: {score.PlayerScore}";
                _spriteBatch.DrawString(_font, scoreText, position, Color.White);
                position.Y += 40;
                number++;
            }
        }
    }
}
