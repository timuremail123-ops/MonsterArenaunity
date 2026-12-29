
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using MonsterArena.Audio;
using MonsterArena.Effects;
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

        // Sperrt die Buttons, solange eine Animation läuft
        private bool isBusy;

        // Animationen, Partikel und Sounds
        private BattleEffects effects;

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

            effects = gameObject.AddComponent<BattleEffects>();
            effects.Setup(playerImage, enemyImage, resultPanel.transform, playerName.font);
            effects.AddNamePlate(playerName);
            effects.AddNamePlate(enemyName);

            StartCoroutine(StartBattle());
        }

        // Initialisiert den aktuellen Kampf
        private IEnumerator StartBattle()
        {
            isBusy = true;

            enemy = enemies[currentEnemyIndex];

            // Spieler für den neuen Kampf vorbereiten
            player.RestoreHealth();
            player.ResetSpecialAttack();

            SetEnemySprite();

            UpdateUI(true);

            // Der letzte Gegner bekommt seine eigene Musik
            bool lastEnemy = currentEnemyIndex == enemies.Length - 1;
            SoundManager.PlayMusic(lastEnemy ? Music.Boss : Music.Battle);

            battleLogText.text =
                $"BATTLE {currentEnemyIndex + 1} / {enemies.Length}: " +
                $"{enemy.Name} enters the arena!\n" +
                (currentEnemyIndex > 0 ? "Health restored. " : "") +
                "Choose your action.";

            StartCoroutine(effects.Banner(
                lastEnemy ? "FINAL BATTLE" : $"BATTLE {currentEnemyIndex + 1}",
                new Color32(213, 177, 107, 255)));

            yield return effects.EnemyEnters(currentEnemyIndex);

            isBusy = false;
            UpdateUI();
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

        // Aktualisiert die gesamte Benutzeroberfläche.
        // Mit instantBars springen die Lebensbalken ohne Animation auf ihren Wert.
        private void UpdateUI(bool instantBars = false)
        {
            // Namen der Kampfteilnehmer anzeigen
            playerName.text = player.Name.ToUpper();
            enemyName.text = enemy.Name.ToUpper();

            // Spielerlebenspunkte aktualisieren
            playerHealthBar.maxValue = player.MaxHealth;
            effects.SetBar(playerHealthBar, player.Health, instantBars);

            playerHealthText.text =
                $"{player.Health} / {player.MaxHealth} HP";

            // Gegnerlebenspunkte aktualisieren
            enemyHealthBar.maxValue = enemy.MaxHealth;
            effects.SetBar(enemyHealthBar, enemy.Health, instantBars);

            enemyHealthText.text =
                $"{enemy.Health} / {enemy.MaxHealth} HP";

            // Verbleibende Heiltränke anzeigen
            potionText.text =
                $"Healing Potions: {player.HealingPotions}";

            // Individuellen Spezialangriff beschriften
            specialButton.GetComponentInChildren<TMP_Text>().text =
                player.SpecialAttackName.ToUpper();

            // Angriff und Verteidigung aktivieren
            bool canAct = !battleFinished && !isBusy;

            attackButton.interactable = canAct;
            defendButton.interactable = canAct;

            // Heilung nur bei Bedarf und vorhandenen Tränken
            healButton.interactable =
                canAct &&
                player.HealingPotions > 0 &&
                player.Health < player.MaxHealth;

            // Spezialangriff nur einmal pro Kampf
            specialButton.interactable =
                canAct &&
                !player.SpecialAttackUsed;
        }

        // Führt einen normalen Angriff aus
        public void Attack()
        {
            if (battleFinished || isBusy)
                return;

            StartCoroutine(AttackTurn());
        }

        private IEnumerator AttackTurn()
        {
            BeginTurn();

            yield return effects.PlayerAttack(player, false);

            int previousHealth = enemy.Health;

            enemy.TakeDamage(player.Attack());

            int damage = previousHealth - enemy.Health;

            battleLogText.text =
                $"{player.Name} deals {damage} damage!";

            effects.EnemyHit(damage, false);

            yield return FinishTurn();
        }

        // Aktiviert die Verteidigung
        public void Defend()
        {
            if (battleFinished || isBusy)
                return;

            StartCoroutine(DefendTurn());
        }

        private IEnumerator DefendTurn()
        {
            BeginTurn();

            player.Defend();

            battleLogText.text =
                $"{player.Name} prepares to defend!";

            yield return effects.Defend();

            yield return FinishTurn();
        }

        // Verwendet einen Heiltrank
        public void Heal()
        {
            if (battleFinished ||
                isBusy ||
                player.HealingPotions <= 0 ||
                player.Health >= player.MaxHealth)
                return;

            StartCoroutine(HealTurn());
        }

        private IEnumerator HealTurn()
        {
            BeginTurn();

            int previousHealth = player.Health;

            player.UseHealingPotion();

            int healedHealth = player.Health - previousHealth;

            battleLogText.text =
                $"{player.Name} restores {healedHealth} HP!";

            UpdateUI();

            yield return effects.Heal(healedHealth);

            yield return FinishTurn();
        }

        // Führt den individuellen Spezialangriff aus
        public void SpecialAttack()
        {
            if (battleFinished || isBusy || player.SpecialAttackUsed)
                return;

            StartCoroutine(SpecialAttackTurn());
        }

        private IEnumerator SpecialAttackTurn()
        {
            BeginTurn();

            battleLogText.text =
                $"{player.Name} uses {player.SpecialAttackName}!";

            yield return effects.PlayerAttack(player, true);

            int previousHealth = enemy.Health;

            enemy.TakeDamage(player.SpecialAttack());

            int damage = previousHealth - enemy.Health;

            battleLogText.text =
                $"{player.Name} uses {player.SpecialAttackName}!\n" +
                $"{damage} damage dealt!";

            effects.EnemyHit(damage, true);

            yield return FinishTurn();
        }

        // Sperrt die Buttons für die Dauer des Zugs
        private void BeginTurn()
        {
            isBusy = true;
            UpdateUI();
        }

        // Beendet den Spielerzug
        private IEnumerator FinishTurn()
        {
            UpdateUI();

            // Kurze Pause, damit der Treffer wirken kann
            yield return new WaitForSeconds(0.5f);

            // Prüfen, ob der Gegner besiegt wurde
            if (!enemy.IsAlive())
            {
                yield return EnemyDefeated();
                yield break;
            }

            // Gegner führt seinen Angriff aus
            yield return EnemyTurn();

            // Prüfen, ob der Spieler besiegt wurde
            if (!player.IsAlive())
            {
                battleFinished = true;

                battleLogText.text +=
                    "\nGAME OVER! You were defeated!";

                UpdateUI();

                yield return new WaitForSeconds(0.5f);
                yield return effects.PlayerDies();

                // Ergebnisfenster bei Niederlage anzeigen
                ShowResult(false);
                yield break;
            }

            yield return new WaitForSeconds(0.4f);

            // Buttons für den nächsten Zug freigeben
            isBusy = false;
            UpdateUI();
        }

        // Führt den gegnerischen Angriff aus
        private IEnumerator EnemyTurn()
        {
            yield return effects.EnemyAttack(currentEnemyIndex);

            int previousHealth = player.Health;
            bool blocked = player.IsDefending;

            player.TakeDamage(enemy.Attack());

            int damage = previousHealth - player.Health;

            battleLogText.text +=
                $"\n{enemy.Name} deals {damage} damage!";

            effects.PlayerHit(damage, blocked);

            UpdateUI();
        }

        // Verarbeitet einen besiegten Gegner
        private IEnumerator EnemyDefeated()
        {
            // Der letzte Treffer bleibt im Protokoll sichtbar
            battleLogText.text += $" {enemy.Name} defeated!";

            yield return effects.EnemyDies();

            // Zum nächsten Gegner wechseln
            currentEnemyIndex++;

            // Prüfen, ob alle Gegner besiegt wurden
            if (currentEnemyIndex >= enemies.Length)
            {
                battleFinished = true;

                battleLogText.text +=
                    "\nVICTORY! YOU ARE THE ARENA CHAMPION!";

                UpdateUI();

                // Ergebnisfenster bei Gesamtsieg anzeigen
                ShowResult(true);

                yield break;
            }

            yield return new WaitForSeconds(0.6f);

            // Nächsten Kampf starten
            yield return StartBattle();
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

            if (victory)
            {
                effects.Celebrate();
            }
            else
            {
                effects.Mourn();
            }

            // Ergebnisfenster sichtbar machen
            resultPanel.SetActive(true);
            StartCoroutine(effects.PopIn(resultPanel.transform));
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
