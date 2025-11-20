using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DuckInvaders
{
    public class GameOver
    {
        private SpriteFont _font;
        private string nameInput = "";
        private Player _player;
        private KeyboardState previousKeyboardState;
        private float blinkTimer = 0f;
        private bool showGameOver = false;
        public event Action<string> OnMenuOptionSelected;


        public GameOver(SpriteFont font, Player player)
        {
            this._font = font;
            this._player = player;

            previousKeyboardState = Keyboard.GetState();
        }

        public void Update(GameTime gameTime)
        {
            KeyboardState k = Keyboard.GetState();

            foreach (var key in k.GetPressedKeys())
            {
                // Kontrollera om key just trycktes ner
                if (previousKeyboardState.IsKeyUp(key))
                {
                    if (key == Keys.Enter)
                    {
                        HighScore.AddScore(nameInput, _player.Score);
                        FormatName();
                        OnMenuOptionSelected?.Invoke("ReturnToMenu");
                    }
                    else if (key == Keys.Back && nameInput.Length > 0)
                    {
                        nameInput = nameInput.Remove(nameInput.Length - 1, 1);
                    }
                    else
                    {
                        char c = KeyToChar(key);
                        if (c != '\0' && nameInput.Length < 20)
                            nameInput += c;

                        FormatName();
                    }
                }
            }
            // Blink-effekt för GAME OVER
            blinkTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

                if (blinkTimer >= 0.4f) 
                {
                    showGameOver = !showGameOver;
                    blinkTimer = 0f;
                }
                previousKeyboardState = k;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            float scale = 0.5f;

            // Bakgrund
            spriteBatch.Draw(Game1.GameBackgroundSprite, new Vector2(-100, 0),
                null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            // Grå box
            Texture2D rectTexture = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
            rectTexture.SetData(new[] { Color.Gray });
            Rectangle menuRect = new Rectangle(140, 140, 550, 250);
            spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);

            // Rubriker ovanför GAME OVER
            Vector2 headerPos1 = new Vector2(280, 90);
            Vector2 headerPos2 = new Vector2(-90,200 );
            Vector2 headerShadowPos1 = headerPos1 + new Vector2(2, 2);
            Vector2 headerShadowPos2 = headerPos2 + new Vector2(2, 2);
            float headerScale = 0.7f;

            spriteBatch.DrawString(_font, "Press Enter to Continue", headerShadowPos1, Color.Black, 0f, Vector2.Zero, headerScale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "Press Enter to Continue", headerPos1, Color.RoyalBlue, 0f, Vector2.Zero, headerScale, SpriteEffects.None, 0f);

            
            // GAME OVER text separat
            Vector2 gameOverPos = new Vector2(210, 160);
            Vector2 gameOverShadowPos = gameOverPos + new Vector2(1, 1);
            float gameOverScale = 2f;

            // GAME OVER blinkande text
            if (showGameOver)
            {
                spriteBatch.DrawString(_font, "GAME OVER", gameOverShadowPos, Color.Black, 0f, Vector2.Zero, gameOverScale, SpriteEffects.None, 0f);
                spriteBatch.DrawString(_font, "GAME OVER", gameOverPos, Color.Red, 0f, Vector2.Zero, gameOverScale, SpriteEffects.None, 0f);
            }

            // Nu deklarera pos och shadowPos för resten av texten
            Vector2 pos = new Vector2(220, 250);           // Startposition under GAME OVER
            Vector2 shadowPos = pos + new Vector2(2, 2);

            float nameScale = 0.7f; // mindre än default 1f

            spriteBatch.DrawString(_font, "Enter your name:", shadowPos, Color.Black, 0f, Vector2.Zero, nameScale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "Enter your name:", pos, Color.DarkOrange, 0f, Vector2.Zero, nameScale, SpriteEffects.None, 0f);

            pos.Y += 40;
            shadowPos.Y += 40;

            spriteBatch.DrawString(_font, nameInput, shadowPos, Color.Black);
            spriteBatch.DrawString(_font, nameInput, pos, Color.Yellow);

            // Lägger till "Exit" en rad under namn-input
            pos.Y += 100;
            shadowPos.Y += 100;

            pos.X += 80;          
            shadowPos.X += 80;

            spriteBatch.DrawString(_font, "Press Escape to Exit", shadowPos, Color.Black, 0f, Vector2.Zero, headerScale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "Press Escape to Exit", pos, Color.RoyalBlue, 0f, Vector2.Zero, headerScale, SpriteEffects.None, 0f);
        }

        private void FormatName()
        {
            if (string.IsNullOrWhiteSpace(nameInput))
                return;

            string[] parts = nameInput.Split(' ');

            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 0) continue;

                if (parts[i].Length > 1)
                    parts[i] = char.ToUpper(parts[i][0]) + parts[i].Substring(1).ToLower();
                else
                    parts[i] = parts[i].ToUpper();
            }
            nameInput = string.Join(" ", parts);
        }

        private char KeyToChar(Keys key)
        {
            if (key == Keys.Space)
                return ' ';

            if (key >= Keys.A && key <= Keys.Z)
                return key.ToString()[0];

            if (key >= Keys.D0 && key <= Keys.D9)
                return (char)('0' + (key - Keys.D0));

            if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
                return (char)('0' + key - Keys.NumPad0);

            return '\0';
        }
    }
}
