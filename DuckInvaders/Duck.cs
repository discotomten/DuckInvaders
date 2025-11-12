using Microsoft.Xna.Framework.Graphics;
using System.Numerics;

namespace DuckInvaders;

public abstract class Duck
{
    public int Score { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public bool IsAlive => Health > 0;
    public Texture2D Texture { get; set; }
    public Vector2 Position { get; set; }

    public Duck(int score, int health, int damage, bool isAlive, Texture2D texture, Vector2 position)
    {
        Score = score;
        Health = health;
        Damage = damage;
        Texture = texture;
        Position = position;
    }

    public abstract void Shoot();


    public abstract void OnDeath();


    public abstract void OnDamage();


    public abstract void Move();
    
    
}