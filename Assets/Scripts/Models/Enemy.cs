using System;
using System.Collections.Generic;
using System.Text;

namespace MonsterArena.Models
{
    // Enemyklasse erbt von der Basisklasse Character
    public class Enemy : Character
    {
        // Konstruktor der Enemy-Klasse
        public Enemy(string name, int maxHealth, int minDamage, int maxDamage, int defense)
            : base(name, maxHealth, minDamage, maxDamage, defense)
        {
        }
    }
}
