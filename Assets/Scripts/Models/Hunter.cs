using System;
using System.Collections.Generic;
using System.Text;

namespace MonsterArena.Models
{
    public class Hunter : Player
    {
        // Name des Spezialangriffs
        public override string SpecialAttackName => "Double Shot";
        public Hunter()
            : base("Hunter", 100, 13, 21, 5 )
        {
        }
        // Spezialangriff für den Hunter: Critical Shot
        public override int SpecialAttack()
        {
            if (SpecialAttackUsed)
            {
                return 0;
            }
            // Makiert den Spezialangriff als verbraucht
            MarkSpecialAttackUsed();
            // gibt den doppelten Angriffsschaden zurück
            return Attack() + Attack();
        }
    }
}
