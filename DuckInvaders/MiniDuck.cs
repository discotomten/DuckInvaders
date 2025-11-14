using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Numerics;

namespace DuckInvaders;

public class MiniDuck : Duck
{
    
    public MiniDuck(int score, int health, int damage, Texture2D texture, Vector2 position) 
        : base(score, health, damage,true, texture, position)
    {
        health = 1;
        score = 1;
        damage = 1;
    }

    public static void Stealth()
    {
        //TODO
    }

    public override void Move()
    {
        //TODO
    }

    public override void OnDamage()
    {

        
        //TODO
    }

    public override void OnDeath()
    {
        //TODO
    }

    public override void Shoot(List<CannonBall>cannonBalls)
    {
        //TODO
    }
}