using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace DuckInvaders;

public class MegaDuck : Duck
{
    public CannonBall SpecialAttackBall { get; private set; }

    public MegaDuck(Texture2D texture, Vector2 position, Texture2D cannonBallTexture)
        : base(

            score: 2,
            health: 2,
            damage: 2,
            true,
            texture: texture,
            position: position,
            cannonBallTexture: cannonBallTexture,
            shootTimer: 4f,
            shootCoolDown: 4f // Väntar 4sek
            )
    
        
    {
    }
    public MegaDuck() { }
    public override void Shoot(List<CannonBall> cannonBalls)
    {
        cannonBalls.Add(new CannonBall(CannonBallTexture, Position, new Vector2(0, 1),5f));
        cannonBalls.Add(new CannonBall(CannonBallTexture, Position, new Vector2(1, 1), 5f));
        cannonBalls.Add(new CannonBall(CannonBallTexture, Position, new Vector2(-1, 1), 5f));
    }

    public void SpecialAttack()
    {

        if (SpecialAttackBall is null || SpecialAttackBall.IsActive == false)
        {
            SpecialAttackBall = new CannonBall(CannonBallTexture, new Vector2(Position.X, Position.Y), new Vector2(0, 1), 7f);
            SpecialAttackBall.Scale = 4.0f;
        }

    }

    public override void OnDeath()
    {
        //TODO
    }

    
}