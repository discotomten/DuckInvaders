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
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }

        private Texture2D texture;

        public bool IsActive = true;

        public float Scale = 0f;

        public Rectangle BoundingBox => new Rectangle((int)Position.X,
            (int)Position.Y,
            texture.Width,
            texture.Height);
        public CannonBall(Texture2D texture, Vector2 startPosition, Vector2 direction, float speed) 
        {
            this.texture = texture;
            Position = startPosition;
            Velocity = direction * speed;
        }

        public CannonBall() { }

        public void UpdateBall(GameTime gameTime)
        {
            Position += Velocity;

            //Inaktivera om den går utanför skärmen
            if (Position.X < 0 || Position.X > 800 || Position.Y < 0 || Position.Y > 480)
                IsActive = false;
        }
        public void DrawBall(SpriteBatch spriteBatch)
        {
            if (IsActive)
                spriteBatch.Draw(texture, Position, Color.White);

        }

        public void DrawSpecialAttack(SpriteBatch spriteBatch)
        {
            if (IsActive)
            {
                spriteBatch.Draw(texture, Position, null, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
            }  
        }
        public void UpdateDuckBall(GameTime gameTime)
        {
            Position += Velocity;
            if (Position.X < 0 || Position.X > 800 || Position.Y < 0 || Position.Y > 480)
                IsActive = false;
        }
        public void DrawDuckBall(SpriteBatch spriteBatch)
        {
            if(IsActive)
            spriteBatch.Draw(texture, Position, Color.Red);
        }
       
    }

}
