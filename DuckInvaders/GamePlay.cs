using DuckInvaders;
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
        private List<CannonBall> _cannonBalls = new List<CannonBall>();
        public static List<Duck> Ducksen = new List<Duck>();
        private Game1 game1;
        private Texture2D miniTexture;
        private Texture2D normalTexture;
        private Texture2D megaTexture;
        private Texture2D cannonBallTexture;

        public GamePlay(SpriteFont font)
        {
            this._font = font;
        }

        public GamePlay(Game1 game1)
        {
            this.game1 = game1;
        }
        public GamePlay() { }

        public List<CannonBall> CannonBalls => _cannonBalls;

        public void LoadContent(ContentManager content)
        {
            miniTexture = content.Load<Texture2D>("anka1");
            normalTexture = content.Load<Texture2D>("anka2");
            megaTexture = content.Load<Texture2D>("normalDuck");
            cannonBallTexture = content.Load<Texture2D>("Kanonkula");

            DuckSetup();

            _font = content.Load<SpriteFont>("font");
            _player = new Player(game1);
            _player.LoadContent(content);
            _player.SetAvatar(Game1.Avatars[Game1.SelectedAvatarIndex]);
        }

        public void UpdateGamePlay(GameTime gameTime)
        {
            foreach (var duck in Ducksen)
            {
                duck.DuckUpdate(gameTime, duck.duckCannonball);
                foreach (var ball in duck.duckCannonball)
                { 
                    ball.UpdateDuckBall(gameTime);
                    if (ball.IsActive && ball.BoundingBox.Intersects(_player.Hitbox))
                    {
                        _player.OnDamage(duck.Damage);
                        ball.IsActive = false;
                    }
                }
                duck.duckCannonball.RemoveAll(b => !b.IsActive);
            }
            Ducksen.RemoveAll(d => !d.IsAlive);
            _player.Update(gameTime);
            foreach (var balls in _player.CannonBalls)
            {
                balls.UpdateBall(gameTime);
                foreach (var duck in Ducksen)
                {
                    if (balls.IsActive && balls.BoundingBox.Intersects(duck.Hitbox))
                    {
                        duck.OnDamage(1);
                        balls.IsActive = false;
                        if (!duck.IsAlive)
                        {
                            _player.Score += duck.Score;
                        }
                    }
                }
            }
            _player.CannonBalls.RemoveAll(p => !p.IsActive);
        }

        public void DrawGameStart(SpriteBatch _spriteBatch)
        {
            float scale = 0.5f;
            //Här ritas bakgrunden
            _spriteBatch.Draw(Game1.GameBackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            _player.PlayerDraw(_spriteBatch);


            foreach (var balls in _player.CannonBalls)
            {
                balls.DrawBall(_spriteBatch);
            }
            DrawPlayerHealth(_spriteBatch);

            foreach (var duck in Ducksen)
            {
                    duck.DuckDraw(_spriteBatch);
                foreach (var ball in duck.duckCannonball)
                    ball.DrawDuckBall(_spriteBatch);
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

        private void DuckSetup()
        {
            var MegaPos = new Vector2(350, 20);
            Ducksen.Add(new MegaDuck(megaTexture, MegaPos, cannonBallTexture));

            for (int i = 0; i < 8; i++)
            {

                var pos = new Vector2(60 + i * 90, 150);

                if (i % 2 == 0)
                {
                    Ducksen.Add(new MiniDuck(miniTexture, pos, cannonBallTexture));
                }
                else
                {
                    Ducksen.Add(new NormalDuck(normalTexture, pos, cannonBallTexture));
                }
            }
        }
    }
}
