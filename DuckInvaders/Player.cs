using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;


namespace DuckInvaders
{
    public class Player
    {
        //Kan behöva ändra åtkomstnivåer för properties/metoder, men det märker vi senare 
        public string Name { get; set; }
        public int Health { get; set; } = 5;
        public int Lives { get; set; } = 3;
        public int Score { get; set; } = 0;
        private float speed = 5f;
        public Texture2D Avatar { get; set; }
        public Vector2 Position { get; set; }

        public Rectangle Hitbox
        {
            get
            {
                float scale = 0.6f;
                int width = (int)(Avatar.Width * scale);
                int height = (int)(Avatar.Height * scale);
                int x = (int)(Position.X + (Avatar.Width - width) / 2);
                int y = (int)(Position.Y + (Avatar.Height - height) / 2);

                return new Rectangle(x, y, width, height);
            }
        }
        public bool IsAlive => Health > 0;
        private SpriteFont _font;
        private List<CannonBall> cannonBalls = new List<CannonBall>();
        private Game1 game1;

        public Player(string name, Texture2D avatar, Vector2 startPosition)
        {
            Name = name;
            Avatar = avatar;
            Position = startPosition;
            
        }

        public Player(Game1 game)
        {
            this.game1 = game;
        }
        public Player(SpriteFont font)
        {
            this._font = font;
        }

        public Player() { }

        public List<CannonBall> CannonBalls => cannonBalls;
        Texture2D _cannonballTexture;

        public void LoadContent(ContentManager content)
        {
            Position = new Vector2(300, 370);
            _cannonballTexture = content.Load<Texture2D>("Kanonkula");
        }
        public void SetAvatar(Texture2D avatar)
        {
            Avatar = avatar;
        }

        //Gör så att man inte kan spamma skott
        KeyboardState previousKeyboard;
        public void Update(GameTime gameTime)
        {

            KeyboardState keyboardState = Keyboard.GetState();
            
            if (keyboardState.IsKeyDown(Keys.Left))
            {
                Position = new Vector2(Position.X - speed, Position.Y);
            }
            if (keyboardState.IsKeyDown(Keys.Right))
            {
                Position = new Vector2(Position.X + speed, Position.Y);
            }
            //Kan behöva kolla i dessa värden beroenden på hur de fungerar med andra avatarer
            if (Position.X < 0)
            {
                Position = new Vector2(0, Position.Y);
            }
            if (Position.X > 780)
            {
                Position = new Vector2(780, Position.Y);
            }
            //Skjutlogiken för Avataren
            if (keyboardState.IsKeyDown(Keys.Space) && previousKeyboard.IsKeyUp(Keys.Space))
            {
                Vector2 startPos = Position;
                Vector2 direction = new Vector2(0, -1);
                float speed = 3f;

                cannonBalls.Add(new CannonBall(_cannonballTexture, Position, direction, speed));
            }
            previousKeyboard = keyboardState;

            
        }
        public void PlayerDraw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Draw(Avatar, Position, Color.White);
            //Draw a rectangle around the player hitbox for testing
            Texture2D rectTexture = new Texture2D(_spriteBatch.GraphicsDevice, Hitbox.Width, Hitbox.Height);
            Color[] data = new Color[Hitbox.Width * Hitbox.Height];
            for (int i = 0; i < data.Length; i++) data[i] = Color.Red * 0.3f;
            rectTexture.SetData(data);
            _spriteBatch.Draw(rectTexture, new Vector2(Hitbox.X, Hitbox.Y), Color.White);

        }

        public void OnDeath()
        {
            game1.gameState = GameState.GameOver;
        }

        //Lite logik som förhoppningsvis funkar 
        public void OnDamage(int damage)
        {
            if(!IsAlive) 
                return;

            Health -= damage;

            if (Health <= 0)
            {
                Lives--;
                if(Lives > 0)
                {
                    Respawn();
                }
                else
                {
                    OnDeath();
                }
            }
            //TODO: Logik för när spelaren tar skada
        }
        public static void Shoot()
        {
            //TODO: Logik för när spelaren skjuter
        }
        public static void Move(Vector2 direction)
        {
            //TODO: Logik för när spelaren rör sig
        }
        private void Respawn()
        {
            Health = 5;
        }
    }
}
