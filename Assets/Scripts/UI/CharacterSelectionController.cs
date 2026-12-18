
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using MonsterArena.Models;
using MonsterArena.Systems;

namespace MonsterArena.UI
{
    // Steuert die grafische Charakterauswahl
    public class CharacterSelectionController : MonoBehaviour
    {
        // Referenzen auf die Charakterwerte der Benutzeroberfläche
        [SerializeField] private TMP_Text barbarianStats;
        [SerializeField] private TMP_Text wizardStats;
        [SerializeField] private TMP_Text hunterStats;

        // Lädt die Charakterwerte beim Öffnen der Szene
        private void Start()
        {
            DisplayStats(barbarianStats, new Barbarian());
            DisplayStats(wizardStats, new Wizard());
            DisplayStats(hunterStats, new Hunter());
        }

        // Überträgt die Charakterwerte in das jeweilige Textfeld
        private void DisplayStats(TMP_Text statsText, Player player)
        {
            statsText.text =
                $"Health: {player.MaxHealth}\n" +
                $"Damage: {player.MinDamage}–{player.MaxDamage}\n" +
                $"Defense: {player.Defense}\n" +
                $"<color=#D5B16B><b>{player.SpecialAttackName}</b></color>";
        }

        // Wählt den Barbarian aus
        public void SelectBarbarian()
        {
            SelectCharacter(new Barbarian());
        }

        // Wählt den Wizard aus
        public void SelectWizard()
        {
            SelectCharacter(new Wizard());
        }

        // Wählt den Hunter aus
        public void SelectHunter()
        {
            SelectCharacter(new Hunter());
        }

        // Speichert den ausgewählten Spielercharakter
        private void SelectCharacter(Player player)
        {
            // Speichert das Spielerobjekt für die Kampfarena
            GameSession.SetPlayer(player);

            // Gibt die Charakterwerte zur Kontrolle aus
            Debug.Log($"Selected character: {player.Name}");
            Debug.Log($"Health: {player.Health}");
            Debug.Log($"Damage: {player.MinDamage}-{player.MaxDamage}");
            Debug.Log($"Defense: {player.Defense}");
            Debug.Log($"Special: {player.SpecialAttackName}");
            Debug.Log($"Healing Potions: {player.HealingPotions}");

            // Öffnet die Kampfarena
            SceneManager.LoadScene("BattleArena");
        }

        // Kehrt zum Hauptmenü zurück
        public void BackToMenu()
        {
            GameSession.ResetSession();

            SceneManager.LoadScene("MainMenu");
        }
    }
}
