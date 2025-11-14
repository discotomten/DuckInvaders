using DuckInvaders;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SharpDX.Direct2D1.Effects;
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
        private MiniDuck _miniDuck = new MiniDuck();
        private NormalDuck _normalDuck = new NormalDuck();
        private MegaDuck _megaDuck = new MegaDuck();
        private List<CannonBall> _cannonBalls = new List<CannonBall>();


        public GamePlay(SpriteFont font)
        {
            this._font = font; 
        }

        public GamePlay()
        {
            _player = new Player();
        }

        public List<CannonBall> CannonBalls => _cannonBalls;

        public void LoadContent(ContentManager content)
        {
            _font = content.Load<SpriteFont>("font");
            _player = new Player();
            _player.LoadContent(content);
            _player.SetAvatar(Game1.Avatars[Game1.SelectedAvatarIndex]);
        }

        public void UpdateGamePlay(GameTime gameTime)
        {
            _miniDuck.DuckUpdate(gameTime, _cannonBalls);

            _player.Update(gameTime);
            foreach (var balls in _player.CannonBalls)
            {
                balls.UpdateBall(gameTime);
            }
            _player.CannonBalls.RemoveAll(p => !p.IsActive);

        }

        public void DrawGameStart(SpriteBatch _spriteBatch)
        {
            float scale = 0.5f;
            //Här ritas bakgrunden
            _spriteBatch.Draw(Game1.GameBackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            _miniDuck.DuckDraw(_spriteBatch);
            _player.PlayerDraw(_spriteBatch);

            foreach(var balls in _player.CannonBalls)
            {
                balls.DrawBall(_spriteBatch);
            }
            DrawPlayerHealth(_spriteBatch);

            DrawDuckCannonBall(_spriteBatch);
           
        }
        private void DrawDuckCannonBall(SpriteBatch _spriteBatch)
        {
            foreach(var balls in _miniDuck.duckCannonball)
            {
                balls.DrawBall(_spriteBatch);
            }
            foreach(var balls in _normalDuck.duckCannonball)
            {
                balls.DrawBall(_spriteBatch);
            }
            foreach(var balls in _megaDuck.duckCannonball)
            {
                balls.DrawBall(_spriteBatch);
            }

        }
        private void DrawPlayerHealth(SpriteBatch _spriteBatch)
        {
            int currentHealth = _player.Health;
            int heartSize = 30;
            int padding = 5;

            for (int i = 0; i < currentHealth; i++)
            {
                Vector2 heartPosition = new Vector2(padding + i * (heartSize + 2), padding);
                _spriteBatch.Draw(Game1.HealthSymbol, heartPosition, Color.White);
            }
        }
    }
}
