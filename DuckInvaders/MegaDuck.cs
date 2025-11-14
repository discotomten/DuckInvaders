using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Numerics;

namespace DuckInvaders;

public class MegaDuck : Duck
{
    public MegaDuck(int score, int health, int damage, Texture2D texture, Vector2 position) 
        : base(score, health, damage,true, texture, position)
    {
        health = 3;
        score = 3;
        damage = 3;
    }

    public static void SpecialAttack()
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