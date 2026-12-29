using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterArena.Audio
{
    // Spielt Soundeffekte und Musik ab und bleibt beim Szenenwechsel erhalten
    [NoAutoStaticsCleanup]
    public class SoundManager : MonoBehaviour
    {
        private const string MutedKey = "MonsterArena.Muted";

        // Zugriff für alle anderen Skripte
        public static SoundManager Instance { get; private set; }

        // Gibt an, ob der Ton ausgeschaltet ist
        public bool IsMuted { get; private set; }

        private readonly Dictionary<Sfx, AudioClip> sfxClips =
            new Dictionary<Sfx, AudioClip>();

        private readonly Dictionary<Music, AudioClip> musicClips =
            new Dictionary<Music, AudioClip>();

        private AudioSource sfxSource;
        private AudioSource musicSource;

        private void Awake()
        {
            Instance = this;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.35f;

            // Alle Effekte vorab berechnen, damit im Kampf nichts ruckelt
            foreach (Sfx sfx in Enum.GetValues(typeof(Sfx)))
            {
                sfxClips[sfx] = CreateClip(
                    sfx.ToString(), SoundSynth.CreateSfx(sfx), SoundSynth.SfxRate);
            }

            foreach (Music music in Enum.GetValues(typeof(Music)))
            {
                musicClips[music] = CreateClip(
                    music.ToString(), SoundSynth.CreateMusic(music), SoundSynth.MusicRate);
            }

            // Letzte Einstellung des Spielers übernehmen
            SetMuted(PlayerPrefs.GetInt(MutedKey, 0) == 1);
        }

        // Spielt einen Soundeffekt ab
        public static void Play(Sfx sfx, float volume = 1f)
        {
            if (Instance != null)
            {
                Instance.sfxSource.PlayOneShot(Instance.sfxClips[sfx], volume);
            }
        }

        // Startet ein Musikstück, falls es nicht schon läuft
        public static void PlayMusic(Music music)
        {
            if (Instance == null)
            {
                return;
            }

            AudioClip clip = Instance.musicClips[music];
            AudioSource source = Instance.musicSource;

            if (source.clip == clip && source.isPlaying)
            {
                return;
            }

            source.clip = clip;
            source.Play();
        }

        public static void StopMusic()
        {
            if (Instance != null)
            {
                Instance.musicSource.Stop();
            }
        }

        // Schaltet den Ton an oder aus und merkt sich die Einstellung
        public void ToggleMute()
        {
            SetMuted(!IsMuted);

            PlayerPrefs.SetInt(MutedKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void SetMuted(bool muted)
        {
            IsMuted = muted;
            AudioListener.volume = muted ? 0f : 1f;
        }

        private static AudioClip CreateClip(string clipName, float[] samples, int rate)
        {
            AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
