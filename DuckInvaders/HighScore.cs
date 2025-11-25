using DuckInvaders;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.Direct2D1.Effects;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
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
        private string MenuHeader { get; } = "High Scores";
        private KeyboardState _currentKeyboard;
        private KeyboardState _previousKeyboard;
        private static readonly string _filePath = "highscores.json";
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
            HighScores = HighScores.OrderByDescending(s => s.PlayerScore).ToList();
            Serialize();
        }
        public static void Serialize()
        {
            string json = JsonSerializer.Serialize(HighScores, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        public static void Deserialize()
        {
            if (!File.Exists(_filePath))
            {
                HighScores = new List<Score> { };
                return;
            }
            string json = File.ReadAllText(_filePath);
            HighScores = JsonSerializer.Deserialize<List<Score>>(json) ?? new List<Score>();
            HighScores = HighScores.OrderByDescending(s => s.PlayerScore).ToList();
        }
        
        public void Update(Game1 game)
        {
            _currentKeyboard = Keyboard.GetState();
            if (IsKeyPressed(Keys.Escape))
            {
                OnMenuOptionSelected?.Invoke("ReturnToMenu");
            }
            _previousKeyboard = _currentKeyboard;
        }
        private bool IsKeyPressed(Keys key)
        {
            return _currentKeyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key);
        }
        public void Draw(SpriteBatch _spriteBatch)
        {
            float scale = 0.5f;

            Vector2 position = new Vector2(150, 150);
            Vector2 shadowPosition = new Vector2(152, 152);
            Vector2 headerPosition = new Vector2(250, 100);
            Vector2 headerShadow = new Vector2(252, 102);
            float textSize = 0.5f;
            float headerSize = 1f;
            _spriteBatch.Draw(Game1.BackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            int number = 1;
            float backgroundScale = 1.4f;
            float maxWidth = HighScores.Select(option => _font.MeasureString(option.ToString()).X).Max();
            float headerWidth = _font.MeasureString(MenuHeader).X;
            float finalWidth = Math.Max(maxWidth, headerWidth) + 40;
            int unscaledMenuWidth = (int)finalWidth;
            int unscaledMenuHeight = HighScores.Count * 50;
            int menuWidth = (int)(unscaledMenuWidth * backgroundScale);
            int menuHeight = (int)(unscaledMenuHeight * backgroundScale);
            int menuX = 140 - (menuWidth - unscaledMenuWidth) / 2;
            int menuY = 140 - (menuHeight - unscaledMenuHeight) / 2;
            Rectangle menuRect = new Rectangle(menuX, menuY, menuWidth, 400);
            _spriteBatch.Draw(Game1.MenuBackgroundTexture, menuRect, Color.Gray * 0.4f);
            _spriteBatch.Draw(Game1.MenuBackgroundTexture, menuRect, Color.Gray * 0.4f);
            _spriteBatch.DrawString(_font, MenuHeader, headerShadow, Color.Black, 0f, Vector2.Zero, headerSize, SpriteEffects.None, 0f);
            _spriteBatch.DrawString(_font, MenuHeader, headerPosition, Color.RoyalBlue, 0f, Vector2.Zero, headerSize, SpriteEffects.None, 0f);
            foreach (var score in HighScores.Take(10).ToList())
            {
                string scoreText = $"{number} - {score.PlayerName}: {score.PlayerScore}";
                _spriteBatch.DrawString(_font, scoreText, shadowPosition, Color.Black, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
                _spriteBatch.DrawString(_font, scoreText, position, Color.Orange, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
                position.Y += 25;
                shadowPosition.Y += 25;
                number++;
            }
        }
    }
}
