
using UnityEngine;
using UnityEngine.SceneManagement;
using MonsterArena.Systems;

namespace MonsterArena.UI
{
    // Steuert das Hauptmenü
    public class MainMenuController : MonoBehaviour
    {
        // Referenz auf die Spielanleitung
        [SerializeField] private GameObject instructionsPanel;

        // Blendet die Spielanleitung beim Start aus
        private void Start()
        {
            instructionsPanel.SetActive(false);
        }

        // Startet einen neuen Spieldurchlauf
        public void StartGame()
        {
            // Setzt die vorherige Spielsession zurück
            GameSession.ResetSession();

            // Öffnet die Charakterauswahl
            SceneManager.LoadScene("CharacterSelection");
        }

        // Öffnet die Spielanleitung
        public void ShowInstructions()
        {
            instructionsPanel.SetActive(true);
        }

        // Schließt die Spielanleitung
        public void HideInstructions()
        {
            instructionsPanel.SetActive(false);
        }

        // Beendet das Spiel
        public void ExitGame()
        {
            Debug.Log("Game closed!");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
