using System.Collections;
using System.Collections.Generic;
using MonsterArena.Audio;
using MonsterArena.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MonsterArena.Effects
{
    // Enthält alle Animationen, Partikel und Sounds der Kampfarena.
    // Die Spielregeln bleiben im BattleArenaController.
    public class BattleEffects : MonoBehaviour
    {
        // Farben der Effekte
        private static readonly Color Gold = new Color32(255, 209, 102, 255);
        private static readonly Color Fire = new Color32(255, 122, 40, 255);
        private static readonly Color Magic = new Color32(96, 190, 255, 255);
        private static readonly Color Green = new Color32(110, 235, 130, 255);
        private static readonly Color Red = new Color32(255, 92, 82, 255);
        private static readonly Color Dust = new Color32(196, 160, 116, 190);
        private static readonly Color Bone = new Color32(235, 228, 205, 255);

        // Eine Figur mit allen Werten, die gerade animiert werden
        private class Actor
        {
            public Image Image;
            public RectTransform Rect;
            public Vector2 BasePosition;
            public Vector2 Offset;
            public float Rotation;
            public float Stretch;
            public float BreathSpeed = 2f;
            public float RedFlash;
            public float Alpha = 1f;
        }

        // Ein einzelner Partikel, zum Beispiel ein Funke
        private class Particle
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Velocity;
            public float Gravity;
            public float Spin;
            public float Age;
            public float Life;
            public float StartSize;
            public float EndSize;
            public Color Color;
        }

        private readonly List<Particle> particles = new List<Particle>();
        private readonly Dictionary<Slider, float> barTargets = new Dictionary<Slider, float>();
        private readonly List<Slider> bars = new List<Slider>();

        private Actor player;
        private Actor enemy;
        private RectTransform layer;
        private RectTransform background;
        private Image shield;
        private TMP_FontAsset font;

        private float shakeStrength;
        private float emberTimer;
        private float confettiTime;

        // ---------- Einrichtung ----------

        // Übernimmt die vorhandenen Bilder aus der Szene
        public void Setup(
            Image playerImage, Image enemyImage, Transform resultPanel, TMP_FontAsset textFont)
        {
            font = textFont;
            player = CreateActor(playerImage, 2f);
            enemy = CreateActor(enemyImage, 1.7f);

            Transform canvas = resultPanel.parent;

            // Eigene Ebene über den Figuren, aber unter dem Ergebnisfenster
            GameObject layerObject = new GameObject("EffectLayer", typeof(RectTransform));
            layer = (RectTransform)layerObject.transform;
            layer.SetParent(canvas, false);
            layer.anchorMin = Vector2.zero;
            layer.anchorMax = Vector2.one;
            layer.sizeDelta = Vector2.zero;
            layer.SetSiblingIndex(resultPanel.GetSiblingIndex());

            // Hintergrund etwas vergrößern, damit beim Wackeln kein Rand sichtbar wird
            background = canvas.Find("ArenaBackground") as RectTransform;

            if (background != null)
            {
                background.localScale = new Vector3(1.05f, 1.05f, 1f);
            }

            shield = CreateImage("Shield", EffectSprites.Ring, Magic, Vector2.zero, 640f);
            shield.gameObject.SetActive(false);
        }

        // Dunkle Fläche hinter einem Namen, damit er vor Himmel und Mauer lesbar ist
        public void AddNamePlate(TMP_Text nameText)
        {
            RectTransform nameRect = nameText.rectTransform;

            GameObject plateObject = new GameObject("NamePlate", typeof(RectTransform));
            RectTransform plate = (RectTransform)plateObject.transform;
            plate.SetParent(nameRect.parent, false);
            plate.SetSiblingIndex(nameRect.GetSiblingIndex());
            plate.anchoredPosition = nameRect.anchoredPosition;
            plate.sizeDelta = new Vector2(400f, 60f);

            Image image = plateObject.AddComponent<Image>();
            image.color = new Color32(24, 16, 26, 170);
            image.raycastTarget = false;
        }

        private static Actor CreateActor(Image image, float breathSpeed)
        {
            return new Actor
            {
                Image = image,
                Rect = image.rectTransform,
                BasePosition = image.rectTransform.anchoredPosition,
                BreathSpeed = breathSpeed
            };
        }

        // ---------- Laufende Animationen ----------

        private void Update()
        {
            if (player == null)
            {
                return;
            }

            float delta = Time.deltaTime;

            // Bildschirmwackeln klingt schnell ab
            shakeStrength = Mathf.Max(0f, shakeStrength - shakeStrength * 7f * delta - delta);
            Vector2 shake = Random.insideUnitCircle * shakeStrength;

            if (background != null)
            {
                background.anchoredPosition = shake * 0.6f;
            }

            UpdateActor(player, shake, delta);
            UpdateActor(enemy, shake, delta);
            UpdateShield();
            UpdateBars(delta);
            UpdateParticles(delta);
            SpawnAmbientParticles(delta);
        }

        private static void UpdateActor(Actor actor, Vector2 shake, float delta)
        {
            // Atmen: Die Figur wird minimal höher und schmaler
            float breath = Mathf.Sin(Time.time * actor.BreathSpeed) * 0.012f;
            float height = 1f + breath + actor.Stretch;
            float width = 1f - breath * 0.5f - actor.Stretch * 0.7f;

            // Der Ausgleich hält die Füße am Boden
            float feet = (height - 1f) * actor.Rect.sizeDelta.y * 0.5f;

            actor.Rect.localScale = new Vector3(width, height, 1f);
            actor.Rect.localRotation = Quaternion.Euler(0f, 0f, actor.Rotation);
            actor.Rect.anchoredPosition =
                actor.BasePosition + actor.Offset + shake + new Vector2(0f, feet);

            actor.RedFlash = Mathf.Max(0f, actor.RedFlash - delta * 3.5f);

            Color color = Color.Lerp(Color.white, new Color(1f, 0.25f, 0.2f), actor.RedFlash);
            color.a = actor.Alpha;
            actor.Image.color = color;
        }

        private void UpdateShield()
        {
            if (!shield.gameObject.activeSelf)
            {
                return;
            }

            float pulse = 1f + Mathf.Sin(Time.time * 5f) * 0.03f;
            shield.rectTransform.anchoredPosition = Position(player);
            shield.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
        }

        // Lässt die Lebensbalken weich zum neuen Wert laufen
        private void UpdateBars(float delta)
        {
            foreach (Slider bar in bars)
            {
                float target = barTargets[bar];
                float value = Mathf.Lerp(bar.value, target, 1f - Mathf.Exp(-9f * delta));

                bar.value = Mathf.Abs(value - target) < 0.1f ? target : value;
            }
        }

        private void UpdateParticles(float delta)
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                Particle particle = particles[i];
                particle.Age += delta;

                if (particle.Age >= particle.Life)
                {
                    Destroy(particle.Rect.gameObject);
                    particles.RemoveAt(i);
                    continue;
                }

                float progress = particle.Age / particle.Life;
                float size = Mathf.Lerp(particle.StartSize, particle.EndSize, progress);

                particle.Velocity += new Vector2(0f, -particle.Gravity * delta);
                particle.Rect.anchoredPosition += particle.Velocity * delta;
                particle.Rect.sizeDelta = new Vector2(size, size);
                particle.Rect.Rotate(0f, 0f, particle.Spin * delta);

                Color color = particle.Color;
                color.a *= 1f - progress * progress;
                particle.Image.color = color;
            }
        }

        // Glut der Fackeln und bei einem Sieg Konfetti
        private void SpawnAmbientParticles(float delta)
        {
            emberTimer -= delta;

            if (emberTimer <= 0f)
            {
                emberTimer = 0.16f;

                Vector2 start = new Vector2(Random.Range(-940f, 940f), Random.Range(-420f, 60f));
                Vector2 drift = new Vector2(Random.Range(-25f, 25f), Random.Range(50f, 130f));

                AddParticle(EffectSprites.Glow, start, drift, 0f,
                    Random.Range(2.5f, 4.5f), Random.Range(8f, 16f), 2f,
                    Color.Lerp(Fire, Gold, Random.value));
            }

            if (confettiTime > 0f)
            {
                confettiTime -= delta;

                Color color = Color.HSVToRGB(Random.value, 0.7f, 1f);
                Vector2 start = new Vector2(Random.Range(-940f, 940f), 560f);
                Vector2 fall = new Vector2(Random.Range(-90f, 90f), Random.Range(-380f, -200f));

                AddParticle(null, start, fall, 60f, 3.2f, Random.Range(12f, 22f), 12f, color);
            }
        }

        // ---------- Angriffe des Spielers ----------

        // Läuft bis zum Moment des Treffers
        public IEnumerator PlayerAttack(Player hero, bool special)
        {
            if (hero is Wizard)
            {
                yield return CastMagic(special);
            }
            else if (hero is Hunter)
            {
                yield return ShootArrow();

                // Double Shot verschießt zwei Pfeile
                if (special)
                {
                    SoundManager.Play(Sfx.Hit, 0.8f);
                    Burst(Position(enemy), Gold, 8, 420f, 18f);
                    enemy.RedFlash = 1f;
                    yield return ShootArrow();
                }
            }
            else
            {
                yield return SwingAxe(special);
            }
        }

        private IEnumerator SwingAxe(bool special)
        {
            // Der Power Strike holt weiter aus und kommt aus der Luft
            float windUp = special ? 0.38f : 0.16f;
            Vector2 leap = special ? new Vector2(-70f, 190f) : new Vector2(-60f, 0f);

            yield return Move(player, leap, special ? 16f : 9f, windUp);

            SoundManager.Play(Sfx.AxeSwing);
            yield return Move(player, new Vector2(520f, 0f), -14f, 0.13f);

            ShowSlash(Position(enemy), special ? Gold : Color.white, special ? 760f : 560f, false);
            StartCoroutine(Move(player, Vector2.zero, 0f, 0.35f));
        }

        private IEnumerator ShootArrow()
        {
            yield return Move(player, new Vector2(-30f, 0f), 4f, 0.16f);

            SoundManager.Play(Sfx.ArrowShot);
            StartCoroutine(Move(player, Vector2.zero, 0f, 0.2f));

            Vector2 start = Position(player) + new Vector2(190f, 60f);
            Image arrow = CreateImage("Arrow", EffectSprites.Arrow, Bone, start, 230f);

            yield return Fly(arrow, start, Position(enemy), 0.2f, 0f, Bone);
        }

        private IEnumerator CastMagic(bool special)
        {
            Color color = special ? Fire : Magic;
            Vector2 staff = Position(player) + new Vector2(165f, 215f);

            SoundManager.Play(Sfx.MagicCast);

            // Energie sammelt sich an der Spitze des Zauberstabs
            Image orb = CreateImage("Orb", EffectSprites.Glow, color, staff, 20f);
            float size = special ? 330f : 170f;
            float duration = special ? 0.5f : 0.28f;

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float current = Mathf.Lerp(20f, size, time / duration);
                orb.rectTransform.sizeDelta = new Vector2(current, current);

                Vector2 direction = Random.insideUnitCircle.normalized;
                AddParticle(EffectSprites.Glow, staff + direction * 150f, direction * -420f,
                    0f, 0.3f, 26f, 6f, color);

                yield return null;
            }

            StartCoroutine(Move(player, new Vector2(30f, 0f), -5f, 0.08f, true));

            yield return Fly(orb, staff, Position(enemy), 0.26f, 70f, color);

            if (special)
            {
                SoundManager.Play(Sfx.Explosion);
                Burst(Position(enemy), Fire, 34, 900f, 90f);
                Burst(Position(enemy), Gold, 20, 600f, 50f);
                ShockWave(Position(enemy), Fire);
            }
        }

        // ---------- Angriffe des Gegners ----------

        // Läuft bis zum Moment des Treffers, index ist die Nummer des Gegners
        public IEnumerator EnemyAttack(int index)
        {
            Sfx[] voices = { Sfx.SkeletonAttack, Sfx.OrcAttack, Sfx.GiantAttack };

            SoundManager.Play(voices[index]);

            if (index == 2)
            {
                // Der Riese springt hoch und stampft auf
                yield return Move(enemy, new Vector2(40f, 160f), -10f, 0.4f);
                yield return Move(enemy, new Vector2(-330f, -20f), 8f, 0.14f);

                Shake(38f);
                Burst(Position(enemy) + new Vector2(0f, -330f), Dust, 22, 620f, 80f);
            }
            else
            {
                yield return Move(enemy, new Vector2(60f, 0f), -8f, 0.24f);
                SoundManager.Play(Sfx.AxeSwing, 0.6f);
                yield return Move(enemy, new Vector2(-480f, 0f), 12f, 0.14f);
            }

            ShowSlash(Position(player), Red, index == 0 ? 480f : 620f, true);
            StartCoroutine(Move(enemy, Vector2.zero, 0f, 0.35f));
        }

        // ---------- Treffer ----------

        public void EnemyHit(int damage, bool special)
        {
            SoundManager.Play(special ? Sfx.HeavyHit : Sfx.Hit);
            Shake(special ? 34f : 13f);

            enemy.RedFlash = 1f;
            Burst(Position(enemy), special ? Gold : Color.white, special ? 24 : 12, 560f, 24f);

            ShowNumber(Position(enemy), damage.ToString(),
                special ? Gold : Color.white, special ? 150f : 96f);

            StartCoroutine(KnockBack(enemy, special ? 95f : 45f));
        }

        public void PlayerHit(int damage, bool blocked)
        {
            SoundManager.Play(blocked ? Sfx.Blocked : Sfx.Hit);
            Shake(blocked ? 7f : 18f);

            if (blocked)
            {
                shield.gameObject.SetActive(false);
                Burst(Position(player), Magic, 20, 640f, 26f);
                ShockWave(Position(player), Magic);
            }
            else
            {
                player.RedFlash = 1f;
                Burst(Position(player), Red, 12, 520f, 22f);
            }

            ShowNumber(Position(player), damage.ToString(), blocked ? Magic : Red, 96f);
            StartCoroutine(KnockBack(player, blocked ? -20f : -45f));
        }

        private IEnumerator KnockBack(Actor actor, float distance)
        {
            yield return Move(actor, new Vector2(distance, 0f), distance * -0.12f, 0.06f);
            yield return Move(actor, Vector2.zero, 0f, 0.22f);
        }

        // ---------- Verteidigen und Heilen ----------

        public IEnumerator Defend()
        {
            SoundManager.Play(Sfx.ShieldUp);
            shield.gameObject.SetActive(true);
            shield.rectTransform.anchoredPosition = Position(player);

            for (float time = 0f; time < 0.3f; time += Time.deltaTime)
            {
                float size = Mathf.Lerp(1000f, 640f, EaseOut(time / 0.3f));
                shield.rectTransform.sizeDelta = new Vector2(size, size);
                yield return null;
            }

            shield.rectTransform.sizeDelta = new Vector2(640f, 640f);
        }

        public IEnumerator Heal(int amount)
        {
            SoundManager.Play(Sfx.Heal);
            ShowNumber(Position(player), "+" + amount, Green, 96f);

            for (int i = 0; i < 22; i++)
            {
                Vector2 start = Position(player) +
                    new Vector2(Random.Range(-190f, 190f), Random.Range(-280f, 60f));

                AddParticle(EffectSprites.Glow, start, new Vector2(0f, Random.Range(170f, 340f)),
                    0f, Random.Range(0.6f, 1.1f), Random.Range(20f, 44f), 4f, Green);
            }

            yield return StretchPulse(player, 0.06f, 0.4f);
        }

        // ---------- Auftritt und Niederlage ----------

        // Der neue Gegner kommt ins Bild
        public IEnumerator EnemyEnters(int index)
        {
            enemy.Alpha = 1f;
            enemy.Rotation = 0f;
            enemy.RedFlash = 0f;

            SoundManager.Play(Sfx.BattleHorn);

            if (index == 2)
            {
                // Der Riese fällt von oben in die Arena
                enemy.Offset = new Vector2(0f, 1100f);
                yield return Wait(0.35f);
                yield return Drop(enemy, 0.32f);

                SoundManager.Play(Sfx.Explosion);
                Shake(55f);
                Burst(Position(enemy) + new Vector2(0f, -330f), Dust, 36, 800f, 110f);
                yield return StretchPulse(enemy, -0.1f, 0.3f);
            }
            else
            {
                enemy.Offset = new Vector2(1000f, 0f);
                yield return Move(enemy, Vector2.zero, 0f, 0.5f);
                Burst(Position(enemy) + new Vector2(0f, -260f), Dust, 12, 340f, 60f);
            }
        }

        public IEnumerator EnemyDies()
        {
            SoundManager.Play(Sfx.EnemyDeath);
            yield return Collapse(enemy, -1f);
            Burst(Position(enemy) + new Vector2(0f, -120f), Bone, 26, 560f, 34f);
        }

        public IEnumerator PlayerDies()
        {
            SoundManager.Play(Sfx.PlayerDeath);
            yield return Collapse(player, 1f);
        }

        private IEnumerator Collapse(Actor actor, float direction)
        {
            Vector2 start = actor.Offset;

            for (float time = 0f; time < 0.75f; time += Time.deltaTime)
            {
                float progress = time / 0.75f;
                float fall = progress * progress;

                actor.Offset = start + new Vector2(-direction * 90f, -230f) * fall;
                actor.Rotation = direction * 75f * fall;
                actor.Alpha = 1f - Mathf.Clamp01((progress - 0.45f) / 0.55f);
                yield return null;
            }

            actor.Alpha = 0f;
        }

        // ---------- Texte und Ergebnis ----------

        // Große Einblendung in der Bildmitte
        public IEnumerator Banner(string text, Color color)
        {
            RectTransform banner = CreateText(text, color, 120f, new Vector2(0f, 90f));

            for (float time = 0f; time < 1.1f; time += Time.deltaTime)
            {
                float zoom = Mathf.Lerp(2.2f, 1f, EaseOut(Mathf.Clamp01(time / 0.22f)));

                // Am Ende zieht sich der Text wieder zusammen
                float exit = Mathf.Clamp01((time - 0.92f) / 0.18f);

                banner.localScale = new Vector3(zoom, zoom * (1f - exit), 1f);
                yield return null;
            }

            Destroy(banner.gameObject);
        }

        public void Celebrate()
        {
            SoundManager.StopMusic();
            SoundManager.Play(Sfx.Victory);
            confettiTime = 7f;
        }

        public void Mourn()
        {
            SoundManager.StopMusic();
            SoundManager.Play(Sfx.Defeat);
        }

        // Lässt das Ergebnisfenster aufspringen
        public IEnumerator PopIn(Transform panel)
        {
            for (float time = 0f; time < 0.35f; time += Time.deltaTime)
            {
                float progress = time / 0.35f;
                float scale = EaseOut(progress) + Mathf.Sin(progress * Mathf.PI) * 0.12f;

                panel.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            panel.localScale = Vector3.one;
        }

        // Setzt das Ziel eines Lebensbalkens, instant springt sofort dorthin
        public void SetBar(Slider bar, float value, bool instant)
        {
            if (!barTargets.ContainsKey(bar))
            {
                bars.Add(bar);
            }

            barTargets[bar] = value;

            if (instant)
            {
                bar.value = value;
            }
        }

        // Aufsteigende Zahl für Schaden und Heilung
        private void ShowNumber(Vector2 position, string text, Color color, float size)
        {
            Vector2 start = position + new Vector2(Random.Range(-60f, 60f), 90f);
            StartCoroutine(FloatText(CreateText(text, color, size, start), start));
        }

        private IEnumerator FloatText(RectTransform text, Vector2 start)
        {
            CanvasGroup group = text.gameObject.AddComponent<CanvasGroup>();

            for (float time = 0f; time < 0.95f; time += Time.deltaTime)
            {
                float progress = time / 0.95f;
                float pop = 1f + Mathf.Max(0f, 0.18f - time) * 4f;

                text.anchoredPosition = start + new Vector2(0f, 170f * EaseOut(progress));
                text.localScale = new Vector3(pop, pop, 1f);
                group.alpha = 1f - Mathf.Clamp01((progress - 0.6f) / 0.4f);
                yield return null;
            }

            Destroy(text.gameObject);
        }

        // ---------- Bausteine ----------

        // Position einer Figur auf der Effekt-Ebene
        private Vector2 Position(Actor actor)
        {
            Vector2 panel = ((RectTransform)actor.Rect.parent).anchoredPosition;
            return panel + actor.BasePosition + actor.Offset;
        }

        private void Shake(float strength)
        {
            shakeStrength = Mathf.Max(shakeStrength, strength);
        }

        // Bewegt eine Figur weich zu einem Versatz, bei back geht sie danach zurück
        private IEnumerator Move(
            Actor actor, Vector2 offset, float rotation, float duration, bool back = false)
        {
            Vector2 startOffset = actor.Offset;
            float startRotation = actor.Rotation;

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float progress = EaseOut(time / duration);

                actor.Offset = Vector2.Lerp(startOffset, offset, progress);
                actor.Rotation = Mathf.Lerp(startRotation, rotation, progress);
                yield return null;
            }

            actor.Offset = offset;
            actor.Rotation = rotation;

            if (back)
            {
                yield return Move(actor, Vector2.zero, 0f, 0.25f);
            }
        }

        // Fallen mit zunehmender Geschwindigkeit
        private IEnumerator Drop(Actor actor, float duration)
        {
            Vector2 start = actor.Offset;

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float progress = time / duration;
                actor.Offset = Vector2.Lerp(start, Vector2.zero, progress * progress);
                yield return null;
            }

            actor.Offset = Vector2.zero;
        }

        private static IEnumerator StretchPulse(Actor actor, float strength, float duration)
        {
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                actor.Stretch = Mathf.Sin(time / duration * Mathf.PI) * strength;
                yield return null;
            }

            actor.Stretch = 0f;
        }

        private static IEnumerator Wait(float duration)
        {
            yield return new WaitForSeconds(duration);
        }

        // Lässt ein Geschoss fliegen, arc bestimmt die Höhe der Flugkurve
        private IEnumerator Fly(
            Image projectile, Vector2 start, Vector2 target, float duration, float arc, Color trail)
        {
            Vector2 direction = target - start;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            projectile.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float progress = time / duration;
                Vector2 position = Vector2.Lerp(start, target, progress) +
                    new Vector2(0f, Mathf.Sin(progress * Mathf.PI) * arc);

                projectile.rectTransform.anchoredPosition = position;
                AddParticle(EffectSprites.Glow, position, Random.insideUnitCircle * 60f,
                    0f, 0.3f, 46f, 6f, trail);
                yield return null;
            }

            Destroy(projectile.gameObject);
        }

        // Funken in alle Richtungen
        private void Burst(Vector2 position, Color color, int count, float speed, float size)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Random.insideUnitCircle.normalized *
                    (speed * Random.Range(0.35f, 1f));

                AddParticle(EffectSprites.Glow, position, velocity, speed * 1.2f,
                    Random.Range(0.35f, 0.75f), size * Random.Range(0.7f, 1.4f), 2f, color);
            }
        }

        private void ShockWave(Vector2 position, Color color)
        {
            AddParticle(EffectSprites.Ring, position, Vector2.zero, 0f, 0.4f, 200f, 1100f, color);
        }

        private void ShowSlash(Vector2 position, Color color, float size, bool toLeft)
        {
            Particle particle = AddParticle(EffectSprites.Slash, position, Vector2.zero,
                0f, 0.24f, size * 0.8f, size, color);

            float angle = toLeft ? 155f : -25f;
            particle.Rect.localRotation = Quaternion.Euler(0f, 0f, angle);
            particle.Spin = toLeft ? 160f : -160f;
        }

        private Particle AddParticle(
            Sprite sprite, Vector2 position, Vector2 velocity, float gravity,
            float life, float startSize, float endSize, Color color)
        {
            Image image = CreateImage("Particle", sprite, color, position, startSize);

            Particle particle = new Particle
            {
                Rect = image.rectTransform,
                Image = image,
                Velocity = velocity,
                Gravity = gravity,
                Spin = sprite == null ? Random.Range(-360f, 360f) : 0f,
                Life = life,
                StartSize = startSize,
                EndSize = endSize,
                Color = color
            };

            particles.Add(particle);
            return particle;
        }

        private Image CreateImage(
            string objectName, Sprite sprite, Color color, Vector2 position, float size)
        {
            GameObject imageObject = new GameObject(objectName, typeof(RectTransform));
            RectTransform rect = (RectTransform)imageObject.transform;
            rect.SetParent(layer, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);

            Image image = imageObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;

            // Effekte dürfen keine Klicks auf die Buttons abfangen
            image.raycastTarget = false;

            return image;
        }

        // Text mit dunklem Schatten, damit er auf jedem Hintergrund lesbar ist
        private RectTransform CreateText(string text, Color color, float size, Vector2 position)
        {
            RectTransform shadow = CreateLabel(
                layer, text, new Color(0f, 0f, 0f, 0.85f), size, position);

            CreateLabel(shadow, text, color, size, new Vector2(-5f, 5f));
            return shadow;
        }

        private RectTransform CreateLabel(
            Transform parent, string text, Color color, float size, Vector2 position)
        {
            GameObject labelObject = new GameObject("EffectText", typeof(RectTransform));
            RectTransform rect = (RectTransform)labelObject.transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(1700f, 220f);

            TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.fontSize = size;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = color;
            label.raycastTarget = false;
            label.text = text;

            return rect;
        }

        // Schneller Start, sanftes Ende
        private static float EaseOut(float progress)
        {
            float rest = 1f - Mathf.Clamp01(progress);
            return 1f - rest * rest * rest;
        }
    }
}
