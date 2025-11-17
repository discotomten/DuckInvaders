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
        
      public GameOver(SpriteFont font) 
      {
            _font = font;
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
