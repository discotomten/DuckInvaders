using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace DuckInvaders;

public class MiniDuck : Duck
{

    public MiniDuck(Texture2D texture, Vector2 position, Texture2D cannonBallTexture)
        : base(
            score: 1,
            health: 1,
            damage: 1,
            isAlive: true,
            texture: texture,
            position: position,
            cannonBallTexture: cannonBallTexture,
            shootTimer: 2f, 
            shootCoolDown: 2f //Väntar 3sek
            )
    { 
    }

    public MiniDuck()
    {
    }

    public override void Shoot(List<CannonBall> cannonBalls)
    {
        cannonBalls.Add(new CannonBall(CannonBallTexture, Position, new Vector2(0, 1), 5f)
        );
        cannonBalls.Add(new CannonBall(CannonBallTexture, Position, new Vector2(0, 1), 5f)
        );
    }

    public static void Stealth()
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