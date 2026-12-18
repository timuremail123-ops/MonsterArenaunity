
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using MonsterArena.Models;
using MonsterArena.Systems;

namespace MonsterArena.UI
{
    // Steuert die Kampfarena und den vollständigen Spielablauf
    public class BattleArenaController : MonoBehaviour
    {
        // Benutzeroberfläche des Spielers
        [Header("Player UI")]
        [SerializeField] private TMP_Text playerName;
        [SerializeField] private Image playerImage;
        [SerializeField] private Slider playerHealthBar;
        [SerializeField] private TMP_Text playerHealthText;
        [SerializeField] private TMP_Text potionText;

        // Benutzeroberfläche des Gegners
        [Header("Enemy UI")]
        [SerializeField] private TMP_Text enemyName;
        [SerializeField] private Image enemyImage;
        [SerializeField] private Slider enemyHealthBar;
        [SerializeField] private TMP_Text enemyHealthText;

        // Kampfprotokoll
        [Header("Battle Log")]
        [SerializeField] private TMP_Text battleLogText;

        // Kampfbuttons
        [Header("Action Buttons")]
        [SerializeField] private Button attackButton;
        [SerializeField] private Button defendButton;
        [SerializeField] private Button healButton;
        [SerializeField] private Button specialButton;

        // Grafiken der Spielercharaktere
        [Header("Player Sprites")]
        [SerializeField] private Sprite barbarianSprite;
        [SerializeField] private Sprite wizardSprite;
        [SerializeField] private Sprite hunterSprite;

        // Grafiken der Gegner
        [Header("Enemy Sprites")]
        [SerializeField] private Sprite skeletonSprite;
        [SerializeField] private Sprite orcSprite;
        [SerializeField] private Sprite giantSprite;

        // Ergebnisfenster
        [Header("Result UI")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TMP_Text resultTitle;
        [SerializeField] private TMP_Text resultText;

        // Aktuelle Kampfteilnehmer
        private Player player;
        private Enemy enemy;

        // Array mit allen Gegnern
        private Enemy[] enemies;

        // Index des aktuellen Gegners
        private int currentEnemyIndex;

        // Speichert, ob das Spiel beendet ist
        private bool battleFinished;

        // Initialisiert das Spiel
        private void Start()
        {
            // Ergebnisfenster beim Spielstart ausblenden
            resultPanel.SetActive(false);

            // Ausgewählten Spieler aus der GameSession übernehmen
            player = GameSession.SelectedPlayer;

            // Standardcharakter für direkte Arena-Tests
            if (player == null)
            {
                player = new Barbarian();
            }

            // Gegner in fester Reihenfolge erstellen
            enemies = new Enemy[]
            {
                new Enemy("Skeleton", 40, 5, 10, 0),
                new Enemy("Orc", 75, 10, 17, 3),
                new Enemy("Giant", 130, 14, 24, 5)
            };

            currentEnemyIndex = 0;
            battleFinished = false;

            SetPlayerSprite();

            StartBattle();
        }

        // Initialisiert den aktuellen Kampf
        private void StartBattle()
        {
            enemy = enemies[currentEnemyIndex];

            // Spieler für den neuen Kampf vorbereiten
            player.RestoreHealth();
            player.ResetSpecialAttack();

            SetEnemySprite();

            UpdateUI();

            battleLogText.text =
                $"BATTLE {currentEnemyIndex + 1} / {enemies.Length}\n" +
                $"{enemy.Name} enters the arena!\n" +
                "Choose your action.";
        }

        // Zeigt die Grafik des ausgewählten Spielers an
        private void SetPlayerSprite()
        {
            if (player is Barbarian)
            {
                playerImage.sprite = barbarianSprite;
            }
            else if (player is Wizard)
            {
                playerImage.sprite = wizardSprite;
            }
            else if (player is Hunter)
            {
                playerImage.sprite = hunterSprite;
            }
        }

        // Zeigt die Grafik und Größe des aktuellen Gegners an
        private void SetEnemySprite()
        {
            switch (currentEnemyIndex)
            {
                case 0:
                    enemyImage.sprite = skeletonSprite;

                    enemyImage.rectTransform.sizeDelta =
                        new Vector2(450, 600);
                    break;

                case 1:
                    enemyImage.sprite = orcSprite;

                    enemyImage.rectTransform.sizeDelta =
                        new Vector2(620, 700);
                    break;

                case 2:
                    enemyImage.sprite = giantSprite;

                    enemyImage.rectTransform.sizeDelta =
                        new Vector2(900, 950);
                    break;
            }
        }

        // Aktualisiert die gesamte Benutzeroberfläche
        private void UpdateUI()
        {
            // Namen der Kampfteilnehmer anzeigen
            playerName.text = player.Name.ToUpper();
            enemyName.text = enemy.Name.ToUpper();

            // Spielerlebenspunkte aktualisieren
            playerHealthBar.maxValue = player.MaxHealth;
            playerHealthBar.value = player.Health;

            playerHealthText.text =
                $"{player.Health} / {player.MaxHealth} HP";

            // Gegnerlebenspunkte aktualisieren
            enemyHealthBar.maxValue = enemy.MaxHealth;
            enemyHealthBar.value = enemy.Health;

            enemyHealthText.text =
                $"{enemy.Health} / {enemy.MaxHealth} HP";

            // Verbleibende Heiltränke anzeigen
            potionText.text =
                $"Healing Potions: {player.HealingPotions}";

            // Individuellen Spezialangriff beschriften
            specialButton.GetComponentInChildren<TMP_Text>().text =
                player.SpecialAttackName.ToUpper();

            // Angriff und Verteidigung aktivieren
            attackButton.interactable = !battleFinished;
            defendButton.interactable = !battleFinished;

            // Heilung nur bei Bedarf und vorhandenen Tränken
            healButton.interactable =
                !battleFinished &&
                player.HealingPotions > 0 &&
                player.Health < player.MaxHealth;

            // Spezialangriff nur einmal pro Kampf
            specialButton.interactable =
                !battleFinished &&
                !player.SpecialAttackUsed;
        }

        // Führt einen normalen Angriff aus
        public void Attack()
        {
            if (battleFinished)
                return;

            int previousHealth = enemy.Health;

            enemy.TakeDamage(player.Attack());

            int damage = previousHealth - enemy.Health;

            battleLogText.text =
                $"{player.Name} deals {damage} damage!";

            FinishTurn();
        }

        // Aktiviert die Verteidigung
        public void Defend()
        {
            if (battleFinished)
                return;

            player.Defend();

            battleLogText.text =
                $"{player.Name} prepares to defend!";

            FinishTurn();
        }

        // Verwendet einen Heiltrank
        public void Heal()
        {
            if (battleFinished ||
                player.HealingPotions <= 0 ||
                player.Health >= player.MaxHealth)
                return;

            int previousHealth = player.Health;

            player.UseHealingPotion();

            int healedHealth = player.Health - previousHealth;

            battleLogText.text =
                $"{player.Name} restores {healedHealth} HP!";

            FinishTurn();
        }

        // Führt den individuellen Spezialangriff aus
        public void SpecialAttack()
        {
            if (battleFinished || player.SpecialAttackUsed)
                return;

            int previousHealth = enemy.Health;

            enemy.TakeDamage(player.SpecialAttack());

            int damage = previousHealth - enemy.Health;

            battleLogText.text =
                $"{player.Name} uses {player.SpecialAttackName}!\n" +
                $"{damage} damage dealt!";

            FinishTurn();
        }

        // Beendet den Spielerzug
        private void FinishTurn()
        {
            // Prüfen, ob der Gegner besiegt wurde
            if (!enemy.IsAlive())
            {
                EnemyDefeated();
                return;
            }

            // Gegner führt seinen Angriff aus
            EnemyTurn();

            // Prüfen, ob der Spieler besiegt wurde
            if (!player.IsAlive())
            {
                battleFinished = true;

                battleLogText.text +=
                    "\nGAME OVER! You were defeated!";

                // Ergebnisfenster bei Niederlage anzeigen
                ShowResult(false);
            }

            // Benutzeroberfläche aktualisieren
            UpdateUI();
        }

        // Führt den gegnerischen Angriff aus
        private void EnemyTurn()
        {
            int previousHealth = player.Health;

            player.TakeDamage(enemy.Attack());

            int damage = previousHealth - player.Health;

            battleLogText.text +=
                $"\n{enemy.Name} deals {damage} damage!";
        }

        // Verarbeitet einen besiegten Gegner
        private void EnemyDefeated()
        {
            string defeatedEnemyName = enemy.Name;

            // Zum nächsten Gegner wechseln
            currentEnemyIndex++;

            // Prüfen, ob alle Gegner besiegt wurden
            if (currentEnemyIndex >= enemies.Length)
            {
                battleFinished = true;

                battleLogText.text =
                    $"{defeatedEnemyName} defeated!\n" +
                    "VICTORY!\n" +
                    "YOU ARE THE ARENA CHAMPION!";

                UpdateUI();

                // Ergebnisfenster bei Gesamtsieg anzeigen
                ShowResult(true);

                return;
            }

            // Nächsten Kampf starten
            StartBattle();

            battleLogText.text =
                $"{defeatedEnemyName} defeated! Health restored.\n" +
                $"BATTLE {currentEnemyIndex + 1} / {enemies.Length}: " +
                $"{enemy.Name} enters the arena!\n" +
                "Choose your action.";
        }

        // Zeigt das Ergebnis des Spieldurchlaufs an
        private void ShowResult(bool victory)
        {
            if (victory)
            {
                resultTitle.text = "VICTORY!";

                // Goldene Überschrift bei Sieg
                resultTitle.color =
                    new Color32(213, 177, 107, 255);

                resultText.text =
                    "YOU ARE THE ARENA CHAMPION!\n" +
                    "All enemies defeated.";
            }
            else
            {
                resultTitle.text = "GAME OVER";

                // Rote Überschrift bei Niederlage
                resultTitle.color =
                    new Color32(229, 115, 115, 255);

                resultText.text =
                    "YOU WERE DEFEATED!\n" +
                    "Your journey ends here.";
            }

            // Ergebnisfenster sichtbar machen
            resultPanel.SetActive(true);
        }

        // Startet einen neuen Spieldurchlauf
        public void RestartGame()
        {
            // Bisherige Spielsession zurücksetzen
            GameSession.ResetSession();

            // Zur Charakterauswahl zurückkehren
            SceneManager.LoadScene("CharacterSelection");
        }
    }
}
