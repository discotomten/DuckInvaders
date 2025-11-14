using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Numerics;

namespace DuckInvaders;

public class MegaDuck : Duck
{
    public MegaDuck(Texture2D texture, Vector2 position, Texture2D cannonBallTexture)
        : base(

            score: 2,
            health: 2,
            damage: 2,
            true,
            texture: texture,
            position: position,
            cannonBallTexture: cannonBallTexture,
            shootTimer: 6f,
            shootCoolDown: 6f
            )
    
        
    {
    }
    public override void Shoot(List<CannonBall> cannonBalls)
    {
        cannonBalls.Add(new CannonBall(CannonBallTexture, Position, new Vector2(0, 1),5f));
        cannonBalls.Add(new CannonBall(CannonBallTexture, Position, new Vector2(0, 1), 5f));
        cannonBalls.Add(new CannonBall(CannonBallTexture, Position, new Vector2(0, 1), 5f));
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

    
}