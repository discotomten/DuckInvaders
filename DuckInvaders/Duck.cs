using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;


namespace DuckInvaders;

public abstract class Duck
{
    public int Score { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public bool IsAlive => Health > 0;
    private Vector2 _startPosition;
    private Vector2 _targetPosition;
    private float _moveProgress;
    private static readonly Random _random = new Random();
    public static int ScreenWidth { get; set; }
    public static int ScreenHeight { get; set; }
    public Texture2D Texture { get; set; }
    
    public Vector2 Position { get; set; } = new Vector2(20, 30);
    protected float ShootTimer {  get; set; }

    public Vector2 MidBoxPoint
    {
        get
        {
            return new Vector2(Position.X + Texture.Width / 2, Position.Y + Texture.Height /2);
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

    //Tid innan varje position uppdateras
    private readonly TimeSpan _movementTime = TimeSpan.FromMilliseconds(2000);

    //Hur långt det gått sedan position uppdaterades förra gången
    private TimeSpan _movementTimer;
  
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
        _startPosition = Position;
        _targetPosition = Position;
        _moveProgress = 1f;
    }

    public Duck() { }
    public List<CannonBall> DuckCannonball { get; set; } = new List<CannonBall>();

    //Gör så att alla subAnkor måste ärva Shoot med override
    public abstract void Shoot(List<CannonBall> cannonBall);
    
    public virtual void Update(GameTime gameTime, List<CannonBall> cannonBall) 
    {
        ShootTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        if(ShootTimer <= 0f)
        {
            Shoot(DuckCannonball);
            ShootTimer = ShootCooldown;
               
        }

        _movementTimer += gameTime.ElapsedGameTime;

        if (_movementTimer >= _movementTime)
        {
            _movementTimer -= _movementTime;
            Move();
        }

        if(_moveProgress < 1f)
        {
            _moveProgress += (float)(gameTime.ElapsedGameTime.TotalMilliseconds / _movementTime.TotalMilliseconds);
            if(_moveProgress > 1f)
                _moveProgress = 1f;
            Position = Vector2.Lerp(_startPosition, _targetPosition, _moveProgress);
        }
    }

    public void DrawDuck(SpriteBatch _spriteBatch)
    {   
        if(IsVisible)
        _spriteBatch.Draw(Texture, Position, Color.White);
    }

    //public void OnDeath(Duck duck)
    //{
        
    //}



    public void OnDamage(int damage)
    {
        Health -= damage;
        //if (!IsAlive)
        //{
        //    OnDeath();
        //}
    }

    public void Move()
    {
        _startPosition = Position;

        int xpos = _random.Next(-200, 200);
        int ypos = _random.Next(-200, 200);
            
        var newTarget = new Vector2(Position.X + xpos, Position.Y + ypos);

        newTarget.X = Math.Clamp(newTarget.X, 0, ScreenWidth - Texture.Width);
        newTarget.Y = Math.Clamp(newTarget.Y, 0, ScreenHeight - Texture.Height - 100);
        _targetPosition = newTarget;
        _moveProgress = 0f;
    }


}