using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using System;
using System.Collections.Generic;
using System.Linq;


namespace DuckInvaders;

public abstract class Duck
{
    public int Score { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public bool IsAlive => Health > 0;
    private int previousXPoisition = new Random().Next(20, 300);
    private int previousYPoisition = new Random().Next(20, 300);
    public Texture2D Texture { get; set; }
    
    public Vector2 Position = new Vector2(20, 30);
    protected float ShootTimer {  get; set; }

    public Vector2 MidBoxPoint
    {
        get
        {
            return new Vector2
                (Position.X = Texture.Width / 2,
                Position.Y = Texture.Height / 2);
        }
    }


    public Rectangle Hitbox
    {
        get
        {
            return new Rectangle
                ((int)MidBoxPoint.X,
                (int)MidBoxPoint.Y,
                Texture.Width,
                Texture.Height
                );
        }
    }
    protected float ShootCooldown { get; set; }
    public Texture2D CannonBallTexture { get; set; }

    private MiniDuck _miniDuck;

    //Tid innan varje position uppdateras
    private static readonly TimeSpan _movementTime = TimeSpan.FromMilliseconds(2000);

    //Hur långt det gått sedan position uppdaterades förra gången
    private TimeSpan _movementTimer;
    
    private bool isFirstTime = true;

    //private Dictionary<Texture2D, Vector2> placedDucks = new Dictionary<Texture2D, Vector2>();

    public bool IsVisible { get; set; } = true;

    public Duck(int score, int health, int damage, bool isAlive, Texture2D texture, Vector2 position, Texture2D cannonBallTexture, float shootTimer, float shootCoolDown)
    {
        Score = score;
        Health = health;
        Damage = damage;
        Texture = texture;
        Position = position;
        CannonBallTexture = cannonBallTexture;
        ShootTimer = shootTimer;
        ShootCooldown = shootCoolDown;
    }

    public Duck() { }
    public List<CannonBall> duckCannonball = new List<CannonBall>();

    //Gör så att alla subAnkor måste ärva Shoot med override
    public abstract void Shoot(List<CannonBall> cannonBall);
    
    public virtual void DuckUpdate(GameTime gameTime, List<CannonBall> cannonBall) 
    {
        ShootTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        if(ShootTimer <= 0f)
        {
            Shoot(duckCannonball);
            ShootTimer = ShootCooldown;
               
        }

        _movementTimer += gameTime.ElapsedGameTime;

        if (_movementTimer >= _movementTime)
        {
            _movementTimer -= _movementTime;
            Move();
        }
    }

    public void DuckDraw(SpriteBatch _spriteBatch)
    {   
        if(IsVisible)
        _spriteBatch.Draw(Texture, Position, Color.White);
    }

    public abstract void OnDeath();


    public void OnDamage(int damage)
    {
        Health -= damage;
        if (!IsAlive)
        {
            OnDeath();
        }
    }

    public void Move()
    {

        
        int xpos = new Random().Next(-50, 50);
        int ypos = new Random().Next(-50, 50);
            
        var newPos = new Vector2(previousXPoisition + xpos, previousYPoisition + ypos);
        previousXPoisition = (int)newPos.X;
        previousYPoisition = (int)newPos.Y;

            
        this.Position = newPos;
        
    }


}