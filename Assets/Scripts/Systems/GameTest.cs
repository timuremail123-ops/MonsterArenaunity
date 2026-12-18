using UnityEngine;
using MonsterArena.Models;

public class GameTest : MonoBehaviour
{
    // Wird beim Spielstart automatisch ausgeführt
    private void Start()
    {
        // Erstellt einen Spieler und einen Gegner
        Player player = new Barbarian();
        Enemy enemy = new Enemy("Skeleton", 40, 5, 10, 0);

        // Gibt die Charakterwerte aus
        Debug.Log("Player: " + player.Name);
        Debug.Log("Player Health: " + player.Health);

        Debug.Log("Enemy: " + enemy.Name);
        Debug.Log("Enemy Health: " + enemy.Health);

        // Führt einen normalen Angriff aus
        int damage = player.Attack();
        enemy.TakeDamage(damage);

        // Gibt das Angriffsergebnis aus
        Debug.Log("Attack Damage: " + damage);
        Debug.Log("Enemy Remaining Health: " + enemy.Health);
    }
}
