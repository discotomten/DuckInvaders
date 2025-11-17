using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuckInvaders
{
    public class GameOver
    {
        private SpriteFont _font;
        private string nameInput = "";
        private Player _player;
        KeyboardState previousKeyboard;
        
      public GameOver(SpriteFont font, Player player) 
      {
            this._font = font;
            this._player = player;
      }

        

        KeyboardState previousKeyboardState;

        public void Update(GameTime gameTime)
        {
            KeyboardState k = Keyboard.GetState();

            foreach (var key in k.GetPressedKeys())
            {
                // kolla om tangenten just trycktes ner (var up i förra frame)
                if (previousKeyboardState.IsKeyUp(key))
                {
                    if (key == Keys.Enter)
                    {
                        HighScore.AddScore(nameInput, _player.Score);
                        nameInput = "";
                    }
                    else if (key == Keys.Back && nameInput.Length > 0)
                    {
                        nameInput = nameInput.Substring(0, nameInput.Length - 1);
                    }
                    else
                    {
                        char c = KeyToChar(key);
                        if (c != '\0' && nameInput.Length < 10)
                            nameInput += c;
                    }
                }
            }
            // Spara state för nästa frame
            previousKeyboardState = k;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            float scale = 0.5f;
            spriteBatch.Draw(Game1.GameBackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "GAME OVER\n\nEnter your name: \n" + nameInput, new Vector2(100, 100), Color.Red);

            // 1. BACKGROUND
            spriteBatch.Draw(Game1.GameBackgroundSprite, new Vector2(-100, 0), null,
                Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            // 2. MENU BACKGROUND BOX (grå rektangel)
            Texture2D rectTexture = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
            rectTexture.SetData(new[] { Color.Gray });

            int menuWidth = 550;
            int menuHeight = 250;

            Rectangle menuRect = new Rectangle(140, 140, menuWidth, menuHeight);
            spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);

            // 3. TEXT POSITIONS
            Vector2 pos = new Vector2(180, 160);
            Vector2 shadowPos = pos + new Vector2(2, 2);
            float textSize = 1f;

            // 4. SHADOW + TEXT
            spriteBatch.DrawString(_font, "GAME OVER", shadowPos, Color.Black, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "GAME OVER", pos, Color.Red, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);

            pos.Y += 60;
            shadowPos.Y += 60;

            spriteBatch.DrawString(_font, "Enter your name:", shadowPos, Color.Black);
            spriteBatch.DrawString(_font, "Enter your name:", pos, Color.DarkOrange);

            pos.Y += 40;
            shadowPos.Y += 40;

            spriteBatch.DrawString(_font, nameInput, shadowPos, Color.Black);
            spriteBatch.DrawString(_font, nameInput, pos, Color.Yellow);


            // Gör första bokstav stor, resten små
            if (nameInput.Length > 1)
                nameInput = char.ToUpper(nameInput[0]) + nameInput.Substring(1).ToLower();
            else
                nameInput = nameInput.ToUpper();
            

        }
        private char KeyToChar(Keys key)
        {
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
