namespace MonsterArena.Models
{
    // Abstrakte Basisklasse für alle Charaktere
    public abstract class Character
    {

        // Eigenschaften eines Charakters
        public string Name { get; }
        public int Health { get; private set; }
        public int MaxHealth { get; }
        public int MinDamage { get; }
        public int MaxDamage { get; }
        public int Defense { get; }

        // Konstruktor zur Initialisierung der Charakterwerte
        protected Character(
            string name,
            int maxHealth,
            int minDamage,
            int maxDamage,
            int defense)
        {
            Name = name;
            MaxHealth = maxHealth;
            Health = MaxHealth;
            MinDamage = minDamage;
            MaxDamage = maxDamage;
            Defense = defense;
        }

        // Berechnet einen zufälligen Angriffsschaden
        public int Attack()
        {
            return UnityEngine.Random.Range(MinDamage, MaxDamage + 1);
        }

        // Verarbeitet eingehenden Schaden
        public virtual void TakeDamage(int damage)
        {
            // Verhindert ungültigen Schaden
            if (damage <= 0)
            {
                return;
            }

            // Berücksichtigt den Verteidigungswert
            int actualDamage = damage - Defense;

            // Stellt mindestens einen Schadenspunkt sicher
            if (actualDamage < 1)
            {
                actualDamage = 1;
            }

            // Reduziert die Lebenspunkte
            Health -= actualDamage;

            // Verhindert negative Lebenspunkte
            if (Health < 0)
            {
                Health = 0;
            }
        }

        // Überprüft, ob der Charakter noch lebt
        public bool IsAlive()
        {
            return Health > 0;
        }

        // Stellt Lebenspunkte wieder her
        protected void Heal(int amount)
        {
            Health += amount;

            // Verhindert das Überschreiten der maximalen Lebenspunkte
            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }
        }
    }
}