using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DuckInvaders;

public class MiniDuck : Duck
{

    private float stealthTimer = 0f;
    private float stealthInterval = 1.5f;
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

    public override void DuckUpdate(GameTime gameTime, List<CannonBall> cannonBall)
    {

        stealthTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (stealthTimer >= stealthInterval)
        {
            IsVisible = !IsVisible;
            stealthTimer = 0f;
        }

        base.DuckUpdate(gameTime, cannonBall);
    }

    //public void Stealth()
    //{
    //    if (IsVisible)
    //    {
    //        IsVisible = false;
    //    }
    //    else
    //    {
    //        IsVisible = true;
    //    }
    //}



    public override void OnDeath()
    {
        //TODO
    }

    
}