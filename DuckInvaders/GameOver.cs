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
                if (previousKeyboardState.IsKeyUp(key))
                {
                    if (key == Keys.Enter)

                   
                    nameInput = "";
                }
                else if (key == Keys.Back && nameInput.Length > 0)
                {
                    nameInput = nameInput.Substring(0, nameInput.Length - 1);
                }
               
            }

        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(_font, "GAME OVER\n\nEnter your name: \n" + nameInput, new Vector2(100, 100), Color.Red);

            
        }
    
    }
}
