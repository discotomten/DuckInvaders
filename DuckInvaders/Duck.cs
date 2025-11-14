using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using SharpDX.Direct2D1;
using System;
using System.Collections.Generic;


namespace DuckInvaders;

public abstract class Duck
{
    public int Score { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public bool IsAlive => Health > 0;
    public Texture2D Texture { get; set; }
    
    public Vector2 Position = new Vector2(20, 30);
    protected float ShootTimer {  get; set; }
    protected float ShootCooldown { get; set; }
    protected Texture2D CannonBallTexture { get; set; }

    //Tid innan varje position uppdateras
    private static readonly TimeSpan _movementTime = TimeSpan.FromMilliseconds(2000);

    //Hur långt det gått sedan position uppdaterades förra gången
    private TimeSpan _movementTimer;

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

    //Gör så att alla subAnkor måste ärva Shoot med override
    public abstract void Shoot(List<CannonBall> cannonBall);

    
    public virtual void DuckUpdate(GameTime gameTime, List<CannonBall> cannonBall) 
    {
        ShootTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        if(ShootTimer <= 0f)
        {
            Shoot(cannonBall);
            ShootTimer = ShootCooldown;
               
        }
        
        /*for (int i = 0; i < Game1.Ducks.Count; i++)
        {
            _spriteBatch.Draw(Game1.Ducks[i], position, Color.White);
            position.X += 90;
        }*/

        _movementTimer += gameTime.ElapsedGameTime;

        if (_movementTimer >= _movementTime)
        {
            _movementTimer -= _movementTime;
            Move();
        }
    }
      
    public abstract void OnDeath();


    public abstract void OnDamage();


    public void Move()
    {


    }
    
    
}