using DuckInvaders;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.CodeDom;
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
        private List<Duck> _ducksen = new List<Duck>();
        private Game1 _game1;
        private Texture2D _miniTexture;
        private Texture2D _normalTexture;
        private Texture2D _megaTexture;
        private Texture2D _cannonBallTexture;
        private float _scale = 0.5f;
        public bool WonGame { get; private set; } = false;

        private float MegaDuckSpecialAttackTimer { get; set; }
        private float MegaDuckSpecialAttackCooldown { get; set; }

        private double _countdownTimer = 30;
      
        private Texture2D _backgroundTexture { get; set; }

        public GamePlay(Game1 game1, Player player)
        {
            this._game1 = game1;
            this._player = player;
        }

        public void ResetGame(GameTime gameTime)
        {
            _ducksen.Clear();
            _player.Health = 5;
            _player.Lives = 3;
            _player.Score = 0;
            _countdownTimer = 30;
            gameTime.TotalGameTime = TimeSpan.Zero;
            WonGame = false;
        }

        public void LoadContent(ContentManager content)
        {
            _miniTexture = content.Load<Texture2D>("normalDuck");
            _normalTexture = content.Load<Texture2D>("anka2");
            _megaTexture = content.Load<Texture2D>("anka1");
            _cannonBallTexture = content.Load<Texture2D>("Kanonkula");

            DuckSetup();

            _font = content.Load<SpriteFont>("font");
            
        }
        public void SetBackground(Texture2D background)
        {
            _backgroundTexture = background;
        }

        public void Update(GameTime gameTime)
        {
            
            if(gameTime.TotalGameTime.TotalSeconds > 30 || _ducksen.Count == 0)
            {
                _game1.gameState = GameState.GameOver;
                WonGame = true;

            }

            _countdownTimer -= gameTime.ElapsedGameTime.TotalSeconds;

            if(_countdownTimer < 0)
            {
                _countdownTimer = 0;
            }

            foreach (var duck in _ducksen)
            {
                if (duck is MegaDuck megaDuck)
                {
                    if (megaDuck.SpecialAttackBall != null)
                    {
                        megaDuck.SpecialAttackBall.UpdateBall(gameTime);

                        if (CheckIfBallIntersects(megaDuck.SpecialAttackBall, _player.Hitbox))
                        {
                            _player.OnDamage(megaDuck.Damage);
                            megaDuck.SpecialAttackBall.IsActive = false;
                        }
                    }
                }

                duck.DuckUpdate(gameTime, duck.duckCannonball);
                foreach (var ball in duck.duckCannonball)
                { 
                    ball.UpdateBall(gameTime);
                    if (CheckIfBallIntersects(ball, _player.Hitbox))
                    {
                        _player.OnDamage(duck.Damage);
                        ball.IsActive = false;
                    }
                }
                duck.duckCannonball.RemoveAll(b => !b.IsActive);
            }
            _ducksen.RemoveAll(d => !d.IsAlive);
            _player.Update(gameTime);
            foreach (var balls in _player.CannonBalls)
            {
                balls.UpdateBall(gameTime);
                foreach (var duck in _ducksen)
                {
                    if (CheckIfBallIntersects(balls, duck.Hitbox))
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

            InvokeMegaDuckSpecialAttack(gameTime);

        }

        public void DrawGamePlay(SpriteBatch _spriteBatch)
        {
            
            DrawBackground(_spriteBatch);
            DrawCountdownTimer(_spriteBatch);
            _player.PlayerDraw(_spriteBatch);
            DrawScore(_spriteBatch);

            foreach (var balls in _player.CannonBalls)
            {
                balls.DrawBall(_spriteBatch);
            }
            DrawPlayerHealth(_spriteBatch);
            DrawPlayerLives(_spriteBatch);
            foreach (var duck in _ducksen)
            {
                    duck.DuckDraw(_spriteBatch);
                foreach (var ball in duck.duckCannonball)
                    ball.DrawDuckBall(_spriteBatch);
            }

            foreach (var duck in _ducksen)
            {
                if (duck is MegaDuck megaDuck)
                {
                    megaDuck.SpecialAttackBall?.DrawSpecialAttack(_spriteBatch);
                }
            }
        }

        private void DrawScore(SpriteBatch _spriteBatch)
        {
            _spriteBatch.DrawString(Game1.GameFont, $"Score: {_player.Score}", new Vector2(550, 10), Color.Gold);
        }

        private void DrawBackground(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Draw(_backgroundTexture, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
        }

        private void DrawCountdownTimer(SpriteBatch _spriteBatch)
        {
            _spriteBatch.DrawString(_font, $"Tid kvar: {_countdownTimer:F0}", new Vector2(550, 70), Color.Gold);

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
        private void DrawPlayerLives(SpriteBatch _spriteBatch)
        {
            int currentLives = _player.Lives;
            
            for(int i = 0; i < currentLives; i++)
            {
                _spriteBatch.Draw(Game1.Avatars[Game1.SelectedAvatarIndex], 
                    new Rectangle(5 + i * 60, 35, 50, 50),Color.White);
            }
        }

        private void DuckSetup()
        {
            var MegaPos = new Vector2(350, 20);
            _ducksen.Add(new MegaDuck(_megaTexture, MegaPos, _cannonBallTexture));

            for (int i = 0; i < 8; i++)
            {

                var pos = new Vector2(60 + i * 90, 150);

                if (i % 2 == 0)
                {
                    _ducksen.Add(new MiniDuck(_miniTexture, pos, _cannonBallTexture));
                }
                else
                {
                    _ducksen.Add(new NormalDuck(_normalTexture, pos, _cannonBallTexture));
                }
            }
        }

        private void InvokeMegaDuckSpecialAttack(GameTime gameTime)
        {

            MegaDuckSpecialAttackTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (MegaDuckSpecialAttackTimer <= 0f)
            {
                foreach (var duck in _ducksen)
                {
                    if (duck is MegaDuck megaDuck)
                    {
                        megaDuck.SpecialAttack();
                    }
                }
                MegaDuckSpecialAttackTimer = MegaDuckSpecialAttackCooldown;
            }
        }

        public bool CheckIfBallIntersects <T>(CannonBall ball, T input)
        {
            if (ball.IsActive && input is Rectangle unitBox && ball.BoundingBox.Intersects(unitBox))
            {
                return true;
            }
            return false;
        }
    }
}
