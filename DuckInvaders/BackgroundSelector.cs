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
    public class BackgroundSelector : Menu
    {
        private SpriteFont _font;
        public event Action<string> OnMenuOptionSelected;


        private List<string> options = new List<string>() { "Pond", "Space", "Desert", "Return" };
        private int selectedBackground = 0;
        public BackgroundSelector(SpriteFont font)
        {
            _font = font;
        }
        public void Update(Game1 game)
        {
            base.Update(game);
        }
        protected override void InvokeOption(int position)
        {
            switch (position)
            {
                case 0:
                    Game1.SelectedBackgroundIndex = 0;
                    OnMenuOptionSelected?.Invoke("ReturnToMenu");
                    break;
                case 1:
                    Game1.SelectedBackgroundIndex = 1;
                    OnMenuOptionSelected?.Invoke("ReturnToMenu");
                    break;
                case 2:
                    Game1.SelectedBackgroundIndex = 2;
                    OnMenuOptionSelected?.Invoke("ReturnToMenu");
                    break;
                case 3:
                    OnMenuOptionSelected?.Invoke("ReturnToMenu");
                    break;
            }
        }
        public void ResetKeyboard()
        {
            previousKeyboard = Keyboard.GetState();
            currentKeyboard = previousKeyboard;
        }
        public void Draw(SpriteBatch _spriteBatch)
        {
            //TODO: Kanske snygga till det här lite mer om vi får tid
            float scale = 0.5f;

            Vector2 position = new Vector2(150, 150);
            Vector2 headerPosition = new Vector2(200, 100);
            Vector2 shadowPosition = new Vector2(152, 152);
            Vector2 headerShadow = new Vector2(202, 102);
            float textSize = 1f;
            _spriteBatch.Draw(Game1.BackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);


            Texture2D rectTexture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
            rectTexture.SetData(new[] { Color.Gray });
            int menuWidth = options.Max().Length * 70;
            int menuHeight = options.Count * 50;
            Rectangle menuRect = new Rectangle(140, 140, menuWidth, menuHeight);
            _spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);

            _spriteBatch.DrawString(_font, "Select Background", headerShadow, Color.Black, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
            _spriteBatch.DrawString(_font, "Select Background", headerPosition, Color.RoyalBlue, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);

            for (int i = 0; i < options.Count; i++)
            {
                Color color = (selectedBackground == i) ? Color.Red : Color.Orange;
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
