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
        private KeyboardState currentKeyboard;
        private KeyboardState previousKeyboard;
        private static readonly string filePath = "highscores.json";
        public event Action<string> OnMenuOptionSelected;

        private static List<Score> HighScores { get; set; } = new List<Score>();
        public HighScore(SpriteFont font)
        {
            _font = font;
            Deserialize();
        }
        public static void AddScore(string name, int score)
        {
            HighScores.Add(new Score(name, score));
            Serialize();
        }
        public static void Serialize()
        {
            string json = JsonSerializer.Serialize(HighScores, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        public static void Deserialize()
        {
            string json = File.ReadAllText(filePath);
            if (!File.Exists(filePath) || string.IsNullOrWhiteSpace(json))
            {
                HighScores = new List<Score> { };
                return;
            }
            HighScores = JsonSerializer.Deserialize<List<Score>>(json) ?? new List<Score>();
        }
        
        public void Update(Game1 game)
        {
            currentKeyboard = Keyboard.GetState();
            if (IsKeyPressed(Keys.Escape))
            {
                OnMenuOptionSelected?.Invoke("ReturnToMenu");
            }
            previousKeyboard = currentKeyboard;
        }
        private bool IsKeyPressed(Keys key)
        {
            return currentKeyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
        }
        public void Draw(SpriteBatch _spriteBatch)
        {
            //TODO: Kanske snygga till det här lite mer om vi får tid
            float scale = 0.5f;
            HighScores = HighScores.OrderByDescending(s => s.PlayerScore).Take(10).ToList();
            Vector2 position = new Vector2(150, 150);
            Vector2 shadowPosition = new Vector2(152, 152);
            int number = 1;
            _spriteBatch.Draw(Game1.BackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            Texture2D rectTexture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
            rectTexture.SetData(new[] { Color.Gray });
            int menuWidth = 580;
            int menuHeight = HighScores.Count * 100;
            Rectangle menuRect = new Rectangle(140, 50, menuWidth, menuHeight);
            _spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);
            _spriteBatch.DrawString(_font, "Press Escape to return", new Vector2(252, 52), Color.Black);
            _spriteBatch.DrawString(_font, "Press Escape to return", new Vector2(250, 50), Color.RoyalBlue);
            foreach (var score in HighScores)
            {
                string scoreText = $"{number} - {score.PlayerName}: {score.PlayerScore}";
                _spriteBatch.DrawString(_font, scoreText, shadowPosition, Color.Black);
                _spriteBatch.DrawString(_font, scoreText, position, Color.Orange);
                position.Y += 40;
                shadowPosition.Y += 40;
                number++;
            }
        }
    }
}
