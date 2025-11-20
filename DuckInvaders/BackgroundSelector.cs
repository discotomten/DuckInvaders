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
        public new event Action<string> OnMenuOptionSelected;

        protected override string MenuHeader { get; } = "Select Background";
        protected override List<string> Options { get; } = new List<string>() { "Pond", "Space", "Desert", "Return" };
        public BackgroundSelector(SpriteFont font) :base(font)
        {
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
            base.Draw(_spriteBatch);
        }
    }
}
