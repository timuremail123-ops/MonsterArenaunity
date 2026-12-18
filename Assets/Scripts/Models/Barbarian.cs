using System;
using System.Collections.Generic;
using System.Text;

namespace MonsterArena.Models
{
    public class Barbarian : Player
    {
        // Name des Spezialangriffs
        public override string SpecialAttackName => "Power Strike";
        public Barbarian() 
            : base("Barbarian", 120, 14, 20, 6)
        {
        }
        // Spezialangriff für den Barbaren: Power Strike
        public override int SpecialAttack()
        {
            if(SpecialAttackUsed)
            {
                return 0;
            }
            // Makiert den Spezialangriff als verbraucht
            MarkSpecialAttackUsed();
            // gibt den doppelten Angriffsschaden zurück
            return Attack() * 2;
        }
    }
}
