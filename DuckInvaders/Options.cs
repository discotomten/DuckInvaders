using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.Design.AxImporter;
using DuckInvaders;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;

namespace DuckInvaders
{
    public class Options
    {
        private KeyboardState previousKeyboard;
        private KeyboardState currentKeyboard;
        private SpriteFont _font;

        private List<string> options = new List<string>() { "gädda", "misse", "player", "Exit" };
        private int selectedAvatar = 0;
        public Options(SpriteFont font)
        {
            _font = font;
        }
        public static void SetAvatar()
        {
            //TODO: Logik för att byta avatar
            int selectedAvatar = 0;
            int chosenAvatar = selectedAvatar;
        }
        private bool IsKeyPressed(Keys key) => currentKeyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
        public void MenuUpdate(Game1 game)
        {
            //Kollar vad nuvarande tilltånd är för keyboard
            currentKeyboard = Keyboard.GetState();

            //Minskar selectedOption om vi trycker på uppåtpil
            if (IsKeyPressed(Keys.Up))
            {
                selectedAvatar--;
            }

            //Ökar selectedOption om vi trycker på nedåtpil
            if (IsKeyPressed(Keys.Down))
            {
                selectedAvatar++;
            }

            //Säkerställer att vi inte är utanför "längden" på listan av options
            if (selectedAvatar < 0)
            {
                selectedAvatar = options.Count - 1;
            }
            else if (selectedAvatar >= options.Count)
            {
                selectedAvatar = 0;
            }

            //Väljer ett menyval med "Enter" -> går till case och logik beroende på vilket option
            if (IsKeyPressed(Keys.Enter))
            {
                switch (selectedAvatar)
                {
                    case 0:
                        break;
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                }
                /* Här triggas eventet som hanterar menyvalet, 
                 behåller ändå switchen utifall vi vill ha någon särskild logik innan vi kallar på eventet
                och kommer in i GameState för menyvalet
                 */
             
            }

            //sätt previous till den här omgångens keyboard
            previousKeyboard = currentKeyboard;

        }
        public void Draw(SpriteBatch _spriteBatch)
        {
            float scale = 0.5f;

            Vector2 position = new Vector2(150, 150);
            _spriteBatch.Draw(Game1.BackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            for (int i = 0; i < options.Count; i++)
            {
                Color color = (selectedAvatar == i) ? Color.Black : Color.White;
                _spriteBatch.DrawString(Game1.GameFont, options[i], position, color);
                position.Y += 50;
            }

        }
        public static void ChangeColour()
        {
            //TODO: Logik för att ändra färg på avatar
        }
    }
}
