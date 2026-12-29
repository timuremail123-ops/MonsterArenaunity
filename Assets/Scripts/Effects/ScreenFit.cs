using UnityEngine;
using UnityEngine.UI;

namespace MonsterArena.Effects
{
    // Passt das Spiel an jede Bildschirmform an, ohne Ränder und ohne
    // dass Buttons oder Texte abgeschnitten werden.
    public class ScreenFit : MonoBehaviour
    {
        // Seitenverhältnis des Arena-Bilds
        private const float BackgroundRatio = 1672f / 941f;

        private CanvasScaler scaler;

        private void Awake()
        {
            scaler = GetComponent<CanvasScaler>();

            FillWithBackground("Background");
            FillWithBackground("ArenaBackground");
        }

        private void Update()
        {
            // Breiter als 16:9 richtet sich nach der Höhe, schmaler nach der Breite
            bool isWide = Screen.width * 9 > Screen.height * 16;
            scaler.matchWidthOrHeight = isWide ? 1f : 0f;
        }

        // Der Hintergrund füllt den Bildschirm, ohne verzerrt zu werden
        private void FillWithBackground(string objectName)
        {
            Transform background = transform.Find(objectName);

            if (background == null)
            {
                return;
            }

            AspectRatioFitter fitter = background.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectRatio = BackgroundRatio;
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        }
    }
}
