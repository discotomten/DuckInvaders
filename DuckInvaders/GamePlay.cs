using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace DuckInvaders
{
    public class GamePlay
    {
        private SpriteFont _font;

        public GamePlay(SpriteFont font)
        {
            this._font = font; 
        }

        public void DrawGameStart(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Draw(Game1.Avatars[0], new Vector2(300, 250), Color.White);
        }
    }
}
