using MonsterArena.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MonsterArena.Effects
{
    // Lässt Buttons beim Berühren wachsen, beim Klicken einfedern und klingen
    public class ButtonFeel : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private Button button;
        private float targetScale = 1f;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void OnDisable()
        {
            targetScale = 1f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            // Gesperrte Buttons bleiben in Normalgröße
            float target = button.interactable ? targetScale : 1f;
            float scale = Mathf.Lerp(
                transform.localScale.x, target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));

            transform.localScale = new Vector3(scale, scale, 1f);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            targetScale = 1.06f;

            if (button.interactable)
            {
                SoundManager.Play(Sfx.ButtonHover);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = 1f;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            targetScale = 0.94f;

            if (button.interactable)
            {
                SoundManager.Play(Sfx.ButtonClick);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            targetScale = 1f;
        }
    }
}
