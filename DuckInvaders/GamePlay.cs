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
        private Player _player;

        public GamePlay(SpriteFont font)
        {
            this._font = font; 
        }

        public GamePlay()
        {
            _player = new Player();
        }

        public void DrawGameStart(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Draw(Game1.Avatars[0], new Vector2(300, 370), Color.White);

            var position = new Vector2(20, 30);
            for(int i = 0; i < Game1.Ducks.Count; i++)
            {
                _spriteBatch.Draw(Game1.Ducks[i], position, Color.White);
                position.X += 90;
            }
        }
    }
}
