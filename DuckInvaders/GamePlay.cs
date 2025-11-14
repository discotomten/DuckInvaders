using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        
       

        public void LoadContent(ContentManager content)
        {
            _player = new Player();
            _player.LoadContent(content);
            _player.SetAvatar(Game1.Avatars[Game1.SelectedAvatarIndex]);
        }

        public void UpdateGamePlay(GameTime gameTime)
        {
            _player.Update(gameTime);
            foreach (var balls in _player.CannonBalls)
            {
                balls.UpdateBall(gameTime);
            }
            _player.CannonBalls.RemoveAll(p => !p.IsActive);

        }

        public void DrawGameStart(SpriteBatch _spriteBatch)
        {


            var position = new Vector2(20, 30);
            for (int i = 0; i < Game1.Ducks.Count; i++)
            {
                _spriteBatch.Draw(Game1.Ducks[i], position, Color.White);
                position.X += 90;
            }
            _player.PlayerDraw(_spriteBatch);
            foreach(var balls in _player.CannonBalls)
            {
                balls.DrawBall(_spriteBatch);
            }
        }
    }
}
