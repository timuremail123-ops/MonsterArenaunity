using MonsterArena.Models;
using Unity.Scripting.LifecycleManagement;

namespace MonsterArena.Systems
{
    // Verwaltet die Daten des aktuellen Spieldurchlaufs
    [NoAutoStaticsCleanup]
    public static class GameSession
    {
        // Speichert den ausgewählten Spielercharakter
        public static Player SelectedPlayer { get; private set; }

        // Übernimmt den ausgewählten Charakter
        public static void SetPlayer(Player player)
        {
            SelectedPlayer = player;
        }

        // Setzt den aktuellen Spielstand zurück
        public static void ResetSession()
        {
            SelectedPlayer = null;
        }
    }
}