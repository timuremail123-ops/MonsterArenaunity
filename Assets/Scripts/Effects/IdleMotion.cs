using UnityEngine;

namespace MonsterArena.Effects
{
    // Sanftes Schweben und Pulsieren für Bilder und Überschriften im Menü
    public class IdleMotion : MonoBehaviour
    {
        // Höhe der Bewegung in Pixeln
        public float bobHeight = 8f;

        // Stärke des Pulsierens, 0.02 entspricht zwei Prozent
        public float pulse;

        // Geschwindigkeit und Versatz, damit nicht alles im Gleichtakt läuft
        public float speed = 1.6f;
        public float phase;

        private RectTransform rect;
        private Vector2 basePosition;

        private void Start()
        {
            rect = (RectTransform)transform;
            basePosition = rect.anchoredPosition;
        }

        private void Update()
        {
            float wave = Mathf.Sin(Time.time * speed + phase);
            float scale = 1f + wave * pulse;

            rect.anchoredPosition = basePosition + new Vector2(0f, wave * bobHeight);
            rect.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
