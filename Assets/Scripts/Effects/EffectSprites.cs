using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterArena.Effects
{
    // Zeichnet die kleinen Grafiken für die Effekte per Code
    [NoAutoStaticsCleanup]
    public static class EffectSprites
    {
        private const int Size = 128;

        private static Sprite glow;
        private static Sprite ring;
        private static Sprite slash;
        private static Sprite arrow;

        // Weicher Lichtpunkt für Funken, Staub und Feuer
        public static Sprite Glow =>
            glow != null ? glow : glow = Draw("Glow", (x, y) =>
            {
                float distance = Mathf.Sqrt(x * x + y * y);
                float value = Mathf.Clamp01(1f - distance);
                return value * value * (3f - 2f * value);
            });

        // Leuchtender Ring für den Schild und Druckwellen
        public static Sprite Ring =>
            ring != null ? ring : ring = Draw("Ring", (x, y) =>
            {
                float distance = Mathf.Sqrt(x * x + y * y);
                float edge = Mathf.Clamp01(1f - Mathf.Abs(distance - 0.86f) / 0.12f);
                float inside = distance < 0.86f ? 0.18f * distance : 0f;
                return Mathf.Max(edge, inside);
            });

        // Sichelförmige Spur eines Schwerthiebs
        public static Sprite Slash =>
            slash != null ? slash : slash = Draw("Slash", (x, y) =>
            {
                float outer = Mathf.Sqrt(x * x + y * y);
                float inner = Mathf.Sqrt((x + 0.32f) * (x + 0.32f) + y * y);
                bool inCrescent = outer < 0.95f && inner > 0.88f;
                return inCrescent ? Mathf.Clamp01((0.95f - outer) * 14f) : 0f;
            });

        // Pfeil, die Spitze zeigt nach rechts
        public static Sprite Arrow =>
            arrow != null ? arrow : arrow = Draw("Arrow", (x, y) =>
            {
                float height = Mathf.Abs(y);
                bool shaft = height < 0.05f && x > -0.9f && x < 0.7f;
                bool head = x >= 0.55f && x < 0.97f && height < (0.97f - x) * 0.55f;
                bool feather = x > -0.95f && x < -0.6f && height < 0.17f
                    && height > (x + 0.6f) * -0.15f;
                return shaft || head || feather ? 1f : 0f;
            });

        // Berechnet die Deckkraft jedes Bildpunkts, x und y laufen von -1 bis 1
        private static Sprite Draw(string spriteName, Func<float, float, float> alpha)
        {
            Color32[] pixels = new Color32[Size * Size];

            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    float x = (column + 0.5f) / Size * 2f - 1f;
                    float y = (row + 0.5f) / Size * 2f - 1f;
                    byte value = (byte)(Mathf.Clamp01(alpha(x, y)) * 255f);

                    pixels[row * Size + column] = new Color32(255, 255, 255, value);
                }
            }

            Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.name = spriteName;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply();

            return Sprite.Create(
                texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f));
        }
    }
}
