using System;
using System.Collections.Generic;
using System.Text;

namespace MonsterArena.Models
{
    public class Wizard : Player
    {
        // Name des Spezialangriffs
        public override string SpecialAttackName => "Fireball";
        public Wizard()
            : base("Wizard", 80, 18, 28, 3)
        {
        }
        // Spezialangriff für den Wizard: Fireball
        public override int SpecialAttack()
        {
            if (SpecialAttackUsed)
            {
                return 0;
            }
            // Makiert den Spezialangriff als verbraucht
            MarkSpecialAttackUsed();
            // gibt den doppelten Angriffsschaden zurück
            return Attack() * 3;
        }
    }
}
