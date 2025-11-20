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
    public class AvatarSelector : Menu
    {
        private SpriteFont _font;
        public event Action<string> OnMenuOptionSelected;
        private string menuHeader = "Select Avatar";

        private List<string> options = new List<string>() { "Pike", "Cat", "Knight", "Return" };
        public AvatarSelector(SpriteFont font)
        {
            _font = font;
        }
        public void ResetKeyboard()
        {
            previousKeyboard = Keyboard.GetState();
            currentKeyboard = previousKeyboard;
        }
        public override void Update(Game1 game)
        {
            base.Update(game);
        }
        protected override void InvokeOption(int position)
        {
            switch (position)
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
        public override void Draw(SpriteBatch _spriteBatch)
        {
            base.Draw(_spriteBatch);
        }
    }
}
