using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using System.Collections.Generic;


namespace DuckInvaders;

public abstract class Duck
{
    public int Score { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public bool IsAlive => Health > 0;
    public Texture2D Texture { get; set; }
    public Vector2 Position { get; set; }
    protected float ShootTimer {  get; set; }
    protected float ShootCooldown { get; set; }

    public Duck(int score, int health, int damage, bool isAlive, Texture2D texture, Vector2 position)
    {
        Score = score;
        Health = health;
        Damage = damage;
        Texture = texture;
        Position = position;
    }

    //Gör så att alla subAnkor måste ärva Shoot med override
    public abstract void Shoot(List<CannonBall> cannonBall);

    
    public virtual void DuckUpdate(GameTime gameTime, List<CannonBall> cannonBall) 
    {
        ShootTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        if(ShootTimer <= 0)
        {
            Shoot(cannonBall);
            ShootTimer = ShootCooldown;
               
        }
    }
      
    public abstract void OnDeath();


    public abstract void OnDamage();


    public abstract void Move();
    
    
}