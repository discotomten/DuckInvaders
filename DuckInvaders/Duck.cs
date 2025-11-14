using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using System.Collections.Generic;


namespace DuckInvaders;

public abstract class Duck
{
    private bool v;

    public int Score { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public bool IsAlive => Health > 0;
    public Texture2D Texture { get; set; }
    public Vector2 Position { get; set; }
    protected float ShootTimer {  get; set; }
    protected float ShootCooldown { get; set; }
    protected Texture2D CannonBallTexture { get; set; }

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

    protected Duck(int score, int health, int damage, bool v, Texture2D texture, System.Numerics.Vector2 position)
    {
        Score = score;
        Health = health;
        Damage = damage;
        this.v = v;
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