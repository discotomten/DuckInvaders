using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DuckInvaders
{
    public class CannonBall
    {
        private Vector2 _position { get; set; }
        private Vector2 Velocity { get; set; }

        private Texture2D _texture;

        public bool IsActive { get; set; } = true;

        public float Scale { get; set; } = 0f;

        public Rectangle BoundingBox => new Rectangle((int)_position.X,
            (int)_position.Y,
            _texture.Width,
            _texture.Height);
        public CannonBall(Texture2D texture, Vector2 startPosition, Vector2 direction, float speed) 
        {
            this._texture = texture;
            _position = startPosition;
            Velocity = direction * speed;
        }

        public CannonBall() { }

        public void UpdateBall(GameTime gameTime)
        {
            _position += Velocity;

            //Inaktivera om den går utanför skärmen
            if (_position.X < 0 || _position.X > 800 || _position.Y < 0 || _position.Y > 480)
                IsActive = false;
        }
        public void DrawBall(SpriteBatch spriteBatch)
        {
            if (IsActive)
                spriteBatch.Draw(_texture, _position, Color.White);

        }

        public void DrawSpecialAttack(SpriteBatch spriteBatch)
        {
            if (IsActive)
            {
                spriteBatch.Draw(_texture, _position, null, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
            }  
        }
        
        public void DrawDuckBall(SpriteBatch spriteBatch)
        {
            if(IsActive)
            spriteBatch.Draw(_texture, _position, Color.Red);
        }
       
    }

}
