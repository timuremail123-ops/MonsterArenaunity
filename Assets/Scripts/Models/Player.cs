namespace MonsterArena.Models
{
    // Abstrakte Spielerklasse erbt von Character
    public abstract class Player : Character
    {
        // Anzahl der verfügbaren Heiltränke
        public int HealingPotions { get; private set; }

        // Gibt an, ob die Spezialfähigkeit bereits benutzt wurde
        public bool SpecialAttackUsed { get; private set; }

        // Gibt an, ob sich der Spieler aktiv verteidigt
        public bool IsDefending { get; private set; }

        // Konstruktor der Spielerklasse
        protected Player(string name, int maxHealth,
                         int minDamage, int maxDamage, int defense)
            : base(name, maxHealth, minDamage, maxDamage, defense)
        {
            HealingPotions = 3;
            SpecialAttackUsed = false;
            IsDefending = false;
        }

        // Verwendet einen Heiltrank
        public bool UseHealingPotion()
        {
            // Prüft, ob Heilung möglich ist
            if (HealingPotions > 0 && Health < MaxHealth && IsAlive())
            {
                // Heilt den Spieler um 25 Lebenspunkte
                Heal(25);
                HealingPotions--;
                return true;
            }

            return false;
        }

        // Stellt alle Lebenspunkte wieder her
        public void RestoreHealth()
        {
            Heal(MaxHealth);
        }

        // Aktiviert die Verteidigungsstellung
        public void Defend()
        {
            IsDefending = true;
        }

        // Erweitert die Schadensberechnung um die aktive Verteidigung
        public override void TakeDamage(int damage)
        {
            // Ignoriert ungültige Schadenswerte
            if (damage <= 0)
            {
                return;
            }

            if (IsDefending)
            {
                // Reduziert den eingehenden Angriffsschaden um 50 Prozent
                damage /= 2;

                // Mindestens ein Schadenspunkt vor passiver Verteidigung
                if (damage < 1)
                {
                    damage = 1;
                }

                // Beendet die aktive Verteidigung
                IsDefending = false;
            }

            // Ruft die Schadensberechnung der Basisklasse auf
            base.TakeDamage(damage);
        }

        // Legt einen individuellen Spezialangriff fest
        public abstract int SpecialAttack();

        // Markiert den Spezialangriff als verbraucht
        protected void MarkSpecialAttackUsed()
        {
            SpecialAttackUsed = true;
        }

        // Macht den Spezialangriff wieder verfügbar
        public void ResetSpecialAttack()
        {
            SpecialAttackUsed = false;
        }
        // Name des individuellen Spezialangriffs
        public abstract string SpecialAttackName { get; }
    }
}