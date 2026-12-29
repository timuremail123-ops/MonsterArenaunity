using MonsterArena.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MonsterArena.Effects
{
    // Startet automatisch mit dem Spiel und richtet in jeder Szene
    // Musik, Button-Effekte und den Ton-Schalter ein.
    // An den Szenen selbst muss dafür nichts geändert werden.
    public class SceneEffects : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateOnGameStart()
        {
            GameObject host = new GameObject("GameFeel");
            DontDestroyOnLoad(host);

            host.AddComponent<SoundManager>();
            host.AddComponent<SceneEffects>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // In der Arena wählt der BattleArenaController die Musik
            if (scene.name != "BattleArena")
            {
                SoundManager.PlayMusic(Music.Menu);
            }

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Canvas canvas = root.GetComponent<Canvas>();

                if (canvas == null)
                {
                    continue;
                }

                canvas.gameObject.AddComponent<ScreenFit>();
                AddMuteButton(canvas);
                AnimateMenu(canvas.transform);

                // Im Browser lässt sich das Spiel nicht per Button beenden
                if (Application.platform == RuntimePlatform.WebGLPlayer)
                {
                    HideExitButton(canvas.transform);
                }

                // Auf dem Handy brauchen Finger mehr Platz als eine Maus
                if (Application.isMobilePlatform)
                {
                    EnlargeForTouch(canvas.transform);
                }

                foreach (Button button in root.GetComponentsInChildren<Button>(true))
                {
                    button.gameObject.AddComponent<ButtonFeel>();
                }
            }
        }

        private static void HideExitButton(Transform canvas)
        {
            Transform exitButton = canvas.Find("ExitButton");

            if (exitButton != null)
            {
                exitButton.gameObject.SetActive(false);
            }
        }

        // Macht die Kampfbuttons höher und die kleinen Texte größer
        private static void EnlargeForTouch(Transform canvas)
        {
            RectTransform actions = canvas.Find("ActionPanel") as RectTransform;

            if (actions == null)
            {
                return;
            }

            actions.anchoredPosition += new Vector2(0f, 26f);
            actions.sizeDelta = new Vector2(actions.sizeDelta.x, 112f);

            foreach (Button button in actions.GetComponentsInChildren<Button>(true))
            {
                RectTransform rect = (RectTransform)button.transform;
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, 106f);

                button.GetComponentInChildren<TMP_Text>(true).fontSize *= 1.35f;
            }

            Transform log = canvas.Find("BattleLogPanel/BattleLogText");

            if (log != null)
            {
                log.GetComponent<TMP_Text>().fontSize *= 1.25f;
            }
        }

        // Bewegt die Überschrift und die Figuren der Charakterauswahl
        private static void AnimateMenu(Transform canvas)
        {
            Transform title = canvas.Find("TitleText");

            if (title != null)
            {
                IdleMotion motion = title.gameObject.AddComponent<IdleMotion>();
                motion.bobHeight = 6f;
                motion.pulse = 0.015f;
            }

            string[] cards = { "BarbarianPanel", "WizardPanel", "Hunter" };

            for (int i = 0; i < cards.Length; i++)
            {
                Transform image = canvas.Find(cards[i] + "/Characterimage");

                if (image != null)
                {
                    IdleMotion motion = image.gameObject.AddComponent<IdleMotion>();
                    motion.phase = i * 2f;
                }
            }
        }

        // Erstellt oben rechts einen Schalter für den Ton
        private static void AddMuteButton(Canvas canvas)
        {
            TMP_Text sample = canvas.GetComponentInChildren<TMP_Text>(true);

            GameObject buttonObject = new GameObject("SoundButton", typeof(RectTransform));
            RectTransform rect = (RectTransform)buttonObject.transform;
            rect.SetParent(canvas.transform, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;

            // Auf dem Handy mehr Abstand zu runden Ecken und Kamera
            rect.anchoredPosition = Application.isMobilePlatform
                ? new Vector2(-90f, -24f)
                : new Vector2(-24f, -20f);
            rect.sizeDelta = new Vector2(210f, 52f);

            Image background = buttonObject.AddComponent<Image>();
            background.color = new Color32(35, 28, 38, 215);

            GameObject labelObject = new GameObject("Label", typeof(RectTransform));
            RectTransform labelRect = (RectTransform)labelObject.transform;
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.sizeDelta = Vector2.zero;

            TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 26f;
            label.color = new Color32(213, 177, 107, 255);
            label.raycastTarget = false;

            if (sample != null)
            {
                label.font = sample.font;
            }

            label.text = MuteLabel();

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() =>
            {
                SoundManager.Instance.ToggleMute();
                label.text = MuteLabel();
            });
        }

        private static string MuteLabel()
        {
            return SoundManager.Instance.IsMuted ? "SOUND: OFF" : "SOUND: ON";
        }
    }
}
