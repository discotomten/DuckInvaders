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

        public GameOver(SpriteFont font, Player player)
        {
            this._font = font;
            this._player = player;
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
                        // TODO: skicka vidare namnet och gå till nästa meny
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

            // Text
            Vector2 pos = new Vector2(180, 160);
            Vector2 shadowPos = pos + new Vector2(2, 2);

            spriteBatch.DrawString(_font, "GAME OVER", shadowPos, Color.Black);
            spriteBatch.DrawString(_font, "GAME OVER", pos, Color.Red);

            pos.Y += 60;
            shadowPos.Y += 60;

            spriteBatch.DrawString(_font, "Enter your name:", shadowPos, Color.Black);
            spriteBatch.DrawString(_font, "Enter your name:", pos, Color.DarkOrange);

            pos.Y += 40;
            shadowPos.Y += 40;

            spriteBatch.DrawString(_font, nameInput, shadowPos, Color.Black);
            spriteBatch.DrawString(_font, nameInput, pos, Color.Yellow);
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
