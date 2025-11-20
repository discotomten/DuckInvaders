using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DuckInvaders
{
    public class GameOver
    {
        private SpriteFont _font;
        private string _nameInput = "";
        private Player _player;
        private KeyboardState previousKeyboardState;
        private float blinkTimer = 0f;
        private bool showGameOver = false;
        public event Action<string> OnMenuOptionSelected;

        private Game1 game1;
        private GamePlay _gamePlay;

        private float _gameOverScale = 2f;
        private Vector2 _gameOverPos;
        private Vector2 _gameOverShadowPos;
        private Vector2 _shadowPos;
        private Vector2 _pos;
        //private float headerScale;
        
        public GameOver(SpriteFont font, Player player, GamePlay gamePlay)
        {
            this._font = font;
            this._player = player;
            this._gamePlay = gamePlay;

            previousKeyboardState = Keyboard.GetState();
        }
        
        public void Update(GameTime gameTime)
        {
            KeyboardState k = Keyboard.GetState();

            foreach (var key in k.GetPressedKeys())
            {
                // Kontrollera om key just trycktes ner
                if (previousKeyboardState.IsKeyUp(key))
                {
                    if (key == Keys.Enter)
                    {
                        HighScore.AddScore(_nameInput, _player.Score);
                        FormatName();
                        _nameInput = "";
                        OnMenuOptionSelected?.Invoke("ReturnToMenu");
                    }
                    else if (key == Keys.Back && _nameInput.Length > 0)
                    {
                        _nameInput = _nameInput.Remove(_nameInput.Length - 1, 1);
                    }
                    else
                    {
                        char c = KeyToChar(key);
                        if (c != '\0' && _nameInput.Length < 20)
                            _nameInput += c;

                        FormatName();
                    }
                }
            }
            // Blink-effekt för GAME OVER & Vinst
            blinkTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

                if (blinkTimer >= 0.4f) 
                {
                    showGameOver = !showGameOver;
                    blinkTimer = 0f;
                }
                previousKeyboardState = k;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
           
            DrawEndGame(spriteBatch);
           

            // GAME OVER blinkande text
            if (_gamePlay.WonGame == true)
            {
                DrawVictory(spriteBatch);
                
            }
            else if(_player.IsAlive == false)
            {
                DrawGameOver(spriteBatch);
            }
 
        }

        private void FormatName()
        {
            if (string.IsNullOrWhiteSpace(_nameInput))
                return;

            string[] parts = _nameInput.Split(' ');

            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 0) continue;

                if (parts[i].Length > 1)
                    parts[i] = char.ToUpper(parts[i][0]) + parts[i].Substring(1).ToLower();
                else
                    parts[i] = parts[i].ToUpper();
            }
            _nameInput = string.Join(" ", parts);
        }

        private char KeyToChar(Keys key)
        {
            if (key == Keys.Space)
                return ' ';

            if (key >= Keys.A && key <= Keys.Z)
                return key.ToString()[0];

            if (key >= Keys.D0 && key <= Keys.D9)
                return (char)('0' + (key - Keys.D0));

            if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
                return (char)('0' + key - Keys.NumPad0);

            return '\0';
        }

        
        public void DrawGameOver(SpriteBatch spriteBatch)
        {

            if (showGameOver)
            {
              spriteBatch.DrawString(_font, "GAME OVER", _gameOverShadowPos, 
                  Color.Black, 0f, Vector2.Zero, _gameOverScale, SpriteEffects.None, 0f);
              spriteBatch.DrawString(_font, "GAME OVER", _gameOverPos, 
                  Color.Red, 0f, Vector2.Zero, _gameOverScale, SpriteEffects.None, 0f);

            }
        }
        public void DrawVictory(SpriteBatch spriteBatch)
        {

            if (showGameOver)
            {
                spriteBatch.DrawString(_font, "VICTORY", _gameOverShadowPos, 
                    Color.Black, 0f, Vector2.Zero, _gameOverScale, SpriteEffects.None, 0f);
                spriteBatch.DrawString(_font, "VICTORY", _gameOverPos, 
                    Color.Red, 0f, Vector2.Zero, _gameOverScale, SpriteEffects.None, 0f);
            }  

        }

        public void DrawEndGame(SpriteBatch spriteBatch)
        {
            float scale = 0.5f;

            // Bakgrund
            spriteBatch.Draw(Game1.GameBackgroundSprite, new Vector2(-100, 0),
                null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            // Grå box
            Texture2D rectTexture = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
            rectTexture.SetData(new[] { Color.Gray });
            Rectangle menuRect = new Rectangle(140, 140, 550, 250);
            spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);

            // Rubriker ovanför GAME OVER
            Vector2 headerPos1 = new Vector2(280, 90);
            Vector2 headerPos2 = new Vector2(-90, 200);
            Vector2 headerShadowPos1 = headerPos1 + new Vector2(2, 2);
            Vector2 headerShadowPos2 = headerPos2 + new Vector2(2, 2);
            float headerScale = 0.7f;

            spriteBatch.DrawString(_font, "Press Enter to Continue", headerShadowPos1,
                Color.Black, 0f, Vector2.Zero, headerScale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "Press Enter to Continue", headerPos1,
                Color.RoyalBlue, 0f, Vector2.Zero, headerScale, SpriteEffects.None, 0f);

            // GAME OVER text separat
            _gameOverPos = new Vector2(210, 160);
            _gameOverShadowPos = _gameOverPos + new Vector2(1, 1);
            _gameOverScale = 2;
            _pos = new Vector2(220, 250);

            float nameScale = 0.7f; // mindre än default 1f

            spriteBatch.DrawString(_font, "Enter your name:", _shadowPos, Color.Black, 0f,
                Vector2.Zero, nameScale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, "Enter your name:", _pos, Color.DarkOrange, 0f,
                Vector2.Zero, nameScale, SpriteEffects.None, 0f);

            _pos.Y += 40;
            _shadowPos.Y += 40;

            spriteBatch.DrawString(_font, _nameInput, _shadowPos, Color.Black);
            spriteBatch.DrawString(_font, _nameInput, _pos, Color.Yellow);

            // Lägger till "Exit" en rad under namn-input
            _pos.Y += 100;
            _shadowPos.Y += 100;

            _pos.X += 80;
            _shadowPos.X += 80;

        }
    }
}

                