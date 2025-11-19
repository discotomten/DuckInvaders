using DuckInvaders;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.Design.AxImporter;

namespace DuckInvaders
{
    public class AvatarSelector
    {
        private KeyboardState previousKeyboard;
        private KeyboardState currentKeyboard;
        private SpriteFont _font;
        public event Action<string> OnMenuOptionSelected;


        private List<string> options = new List<string>() { "Pike", "Cat", "Knight", "Return" };
        private int selectedAvatar = 0;
        public AvatarSelector(SpriteFont font)
        {
            _font = font;
        }
        private bool IsKeyPressed(Keys key) => currentKeyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
        public void ResetKeyboard()
        {
            previousKeyboard = Keyboard.GetState();
            currentKeyboard = previousKeyboard;
        }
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
                        Game1.SelectedAvatarIndex = 0;
                        OnMenuOptionSelected?.Invoke("ReturnToMenu");
                        break;
                    case 1:
                        Game1.SelectedAvatarIndex = 1;
                        OnMenuOptionSelected?.Invoke("ReturnToMenu");
                        break;
                    case 2:
                        Game1.SelectedAvatarIndex = 2;
                        OnMenuOptionSelected?.Invoke("ReturnToMenu");
                        break;
                    case 3:
                        OnMenuOptionSelected?.Invoke("ReturnToMenu");
                        break;
                }

            }
            //sätt previous till den här omgångens keyboard
            previousKeyboard = currentKeyboard;
        }
        public void Draw(SpriteBatch _spriteBatch)
        {
            //TODO: Kanske snygga till det här lite mer om vi får tid
            float scale = 0.5f;

            Vector2 position = new Vector2(150, 150);
            Vector2 headerPosition = new Vector2(250, 100);
            Vector2 shadowPosition = new Vector2(152, 152);
            Vector2 headerShadow = new Vector2(252, 102);
            float textSize = 1f;
            _spriteBatch.Draw(Game1.BackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);


            Texture2D rectTexture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
            rectTexture.SetData(new[] { Color.Gray });
            int menuWidth = options.Max().Length * 70;
            int menuHeight = options.Count * 50;
            Rectangle menuRect = new Rectangle(140, 140, menuWidth, menuHeight);
            _spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);

            _spriteBatch.DrawString(_font, "Select Avatar",headerShadow, Color.Black, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
            _spriteBatch.DrawString(_font, "Select Avatar",headerPosition, Color.RoyalBlue, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);

            for (int i = 0; i < options.Count; i++)
            {
                Color color = (selectedAvatar == i) ? Color.Red : Color.Orange;
                _spriteBatch.DrawString(_font, options[i], shadowPosition, Color.Black, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
                _spriteBatch.DrawString(_font, options[i], position, color, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
                position.Y += 50;
                shadowPosition.Y += 50;
            }
        }
        public static void ChangeColour()
        {
            //TODO: Logik för att ändra färg på avatar
        }
    }
}
