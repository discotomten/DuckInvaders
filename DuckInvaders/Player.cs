using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DuckInvaders
{
    public class Player
    {
        //Kan behöva ändra åtkomstnivåer för properties/metoder, men det märker vi senare 
        private string Name { get; set; }
        private int Health { get; set; } = 5;
        private int Lives { get; set; } = 3;
        private int Score { get; set; } = 0;
        private Texture2D Avatar;
        private Vector2 Position;
        public Player(string name, Texture2D avatar, Vector2 startPosition)
        {
            Name = name;
            Avatar = avatar;
            Position = startPosition;
            Lives = 3;
            Score = 0;
            Health = 5;
        }
        public static void OnDeath()
        {
            //TODO: Logik för när spelaren dör
        }
        public static void OnDamage(int damage)
        {
            //TODO: Logik för när spelaren tar skada
        }
        public static void Shoot()
        {
            //TODO: Logik för när spelaren skjuter
        }
        public static void Move(Vector2 direction)
        {
            //TODO: Logik för när spelaren rör sig
        }
    }
}
