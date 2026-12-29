using System;

namespace MonsterArena.Audio
{
    // Alle Soundeffekte des Spiels
    public enum Sfx
    {
        ButtonHover,
        ButtonClick,
        AxeSwing,
        ArrowShot,
        MagicCast,
        Hit,
        HeavyHit,
        Explosion,
        ShieldUp,
        Blocked,
        Heal,
        SkeletonAttack,
        OrcAttack,
        GiantAttack,
        EnemyDeath,
        PlayerDeath,
        BattleHorn,
        Victory,
        Defeat
    }

    // Alle Musikstücke des Spiels
    public enum Music
    {
        Menu,
        Battle,
        Boss
    }

    // Erzeugt alle Sounds und die Musik per Code.
    // Dadurch braucht das Projekt keine Audiodateien und keine fremden Lizenzen.
    // Die Klasse nutzt bewusst keine Unity-Funktionen, nur Mathematik.
    public static class SoundSynth
    {
        public const int SfxRate = 44100;
        public const int MusicRate = 22050;

        // Wellenformen für den Klang
        private enum Wave
        {
            Sine,
            Triangle,
            Square,
            Saw
        }

        // ---------- Soundeffekte ----------

        // Berechnet einen Soundeffekt als Liste von Lautstärkewerten
        public static float[] CreateSfx(Sfx sfx)
        {
            Random random = new Random(100 + (int)sfx);
            float[] b;

            switch (sfx)
            {
                case Sfx.ButtonHover:
                    b = NewBuffer(0.06f);
                    Tone(b, 0f, 0.05f, 900, 1100, Wave.Sine, 0.5f, 0.004f, 3f);
                    return Normalize(b, 0.12f);

                case Sfx.ButtonClick:
                    b = NewBuffer(0.14f);
                    Tone(b, 0f, 0.05f, 520, 420, Wave.Triangle, 0.8f, 0.002f, 4f);
                    Tone(b, 0.04f, 0.09f, 780, 780, Wave.Triangle, 0.7f, 0.002f, 4f);
                    return Normalize(b, 0.35f);

                case Sfx.AxeSwing:
                    b = NewBuffer(0.32f);
                    Noise(b, random, 0f, 0.3f, 500, 3200, 0.9f, 0.12f, 2.2f);
                    Tone(b, 0.02f, 0.25f, 180, 90, Wave.Sine, 0.3f, 0.06f, 2f);
                    return Normalize(b, 0.55f);

                case Sfx.ArrowShot:
                    b = NewBuffer(0.35f);
                    Tone(b, 0f, 0.16f, 330, 150, Wave.Saw, 0.5f, 0.001f, 6f);
                    Noise(b, random, 0.02f, 0.3f, 6000, 1800, 0.6f, 0.01f, 3f);
                    return Normalize(b, 0.55f);

                case Sfx.MagicCast:
                    b = NewBuffer(0.6f);
                    Tone(b, 0f, 0.5f, 240, 960, Wave.Sine, 0.5f, 0.1f, 1.6f);
                    Tone(b, 0f, 0.5f, 362, 1448, Wave.Triangle, 0.3f, 0.12f, 1.6f);
                    for (int i = 0; i < 6; i++)
                    {
                        Tone(b, 0.08f + i * 0.06f, 0.16f,
                            1200 + i * 210, 1300 + i * 210, Wave.Sine, 0.22f, 0.004f, 4f);
                    }
                    return Normalize(b, 0.5f);

                case Sfx.Hit:
                    b = NewBuffer(0.25f);
                    Noise(b, random, 0f, 0.12f, 4200, 500, 0.9f, 0.001f, 4f);
                    Tone(b, 0f, 0.22f, 190, 60, Wave.Sine, 1f, 0.001f, 4f);
                    return Normalize(b, 0.75f);

                case Sfx.HeavyHit:
                    b = NewBuffer(0.55f);
                    Noise(b, random, 0f, 0.3f, 5200, 250, 1f, 0.001f, 4f);
                    Tone(b, 0f, 0.5f, 150, 34, Wave.Sine, 1.2f, 0.001f, 3.5f);
                    Tone(b, 0f, 0.18f, 1250, 1180, Wave.Square, 0.12f, 0.001f, 5f);
                    return Normalize(b, 0.9f);

                case Sfx.Explosion:
                    b = NewBuffer(1.1f);
                    Noise(b, random, 0f, 1.05f, 3800, 120, 1.2f, 0.004f, 3f);
                    Noise(b, random, 0.05f, 0.7f, 900, 90, 1f, 0.02f, 2.5f);
                    Tone(b, 0f, 0.8f, 110, 28, Wave.Sine, 1.1f, 0.002f, 3f);
                    return Normalize(b, 0.95f);

                case Sfx.ShieldUp:
                    b = NewBuffer(0.5f);
                    Bell(b, 0f, 0.45f, 440, 0.5f);
                    Bell(b, 0.07f, 0.42f, 660, 0.5f);
                    return Normalize(b, 0.5f);

                case Sfx.Blocked:
                    b = NewBuffer(0.5f);
                    Noise(b, random, 0f, 0.06f, 7000, 2500, 0.7f, 0.001f, 4f);
                    Bell(b, 0f, 0.48f, 523, 0.7f);
                    Bell(b, 0f, 0.35f, 811, 0.5f);
                    return Normalize(b, 0.65f);

                case Sfx.Heal:
                    b = NewBuffer(0.95f);
                    int[] healNotes = { 72, 76, 79, 84, 88 };
                    for (int i = 0; i < healNotes.Length; i++)
                    {
                        Bell(b, i * 0.08f, 0.55f, Frequency(healNotes[i]), 0.45f);
                    }
                    return Normalize(b, 0.55f);

                case Sfx.SkeletonAttack:
                    b = NewBuffer(0.45f);
                    // Klappernde Knochen
                    for (int i = 0; i < 7; i++)
                    {
                        float pitch = 700 + random.Next(0, 900);
                        Tone(b, i * 0.045f, 0.05f, pitch, pitch * 0.8f,
                            Wave.Triangle, 0.8f, 0.001f, 6f);
                    }
                    Noise(b, random, 0.1f, 0.3f, 900, 4200, 0.4f, 0.12f, 2f);
                    return Normalize(b, 0.55f);

                case Sfx.OrcAttack:
                    b = NewBuffer(0.6f);
                    Growl(b, random, 0f, 0.55f, 125, 82, 24f);
                    return Normalize(b, 0.65f);

                case Sfx.GiantAttack:
                    b = NewBuffer(0.95f);
                    Growl(b, random, 0f, 0.9f, 78, 42, 17f);
                    return Normalize(b, 0.85f);

                case Sfx.EnemyDeath:
                    b = NewBuffer(0.95f);
                    Growl(b, random, 0f, 0.65f, 170, 45, 28f);
                    Noise(b, random, 0.45f, 0.4f, 700, 100, 1.1f, 0.004f, 3f);
                    Tone(b, 0.45f, 0.4f, 90, 32, Wave.Sine, 1f, 0.002f, 3f);
                    return Normalize(b, 0.8f);

                case Sfx.PlayerDeath:
                    b = NewBuffer(1f);
                    Tone(b, 0f, 0.7f, 420, 90, Wave.Triangle, 0.7f, 0.01f, 1.8f);
                    Noise(b, random, 0.5f, 0.4f, 600, 90, 1f, 0.004f, 3f);
                    Tone(b, 0.5f, 0.4f, 85, 30, Wave.Sine, 1f, 0.002f, 3f);
                    return Normalize(b, 0.75f);

                case Sfx.BattleHorn:
                    b = NewBuffer(1.15f);
                    Horn(b, 0f, 0.28f, 50, 0.6f);
                    Horn(b, 0.28f, 0.82f, 57, 0.7f);
                    Horn(b, 0.28f, 0.82f, 50, 0.4f);
                    return Normalize(b, 0.55f);

                case Sfx.Victory:
                    b = NewBuffer(3f);
                    // Kleine Fanfare in C-Dur
                    int[] fanfare = { 67, 67, 67, 72, 71, 72, 76 };
                    float[] starts = { 0f, 0.14f, 0.28f, 0.42f, 0.84f, 1.05f, 1.26f };
                    float[] lengths = { 0.13f, 0.13f, 0.13f, 0.4f, 0.2f, 0.2f, 1.6f };
                    for (int i = 0; i < fanfare.Length; i++)
                    {
                        Horn(b, starts[i], lengths[i], fanfare[i], 0.6f);
                        Horn(b, starts[i], lengths[i], fanfare[i] - 12, 0.4f);
                    }
                    Horn(b, 1.26f, 1.6f, 67, 0.45f);
                    Horn(b, 1.26f, 1.6f, 60, 0.45f);
                    Noise(b, random, 1.26f, 1.5f, 9000, 5000, 0.35f, 0.002f, 3f);
                    return Normalize(b, 0.8f);

                case Sfx.Defeat:
                    b = NewBuffer(2.7f);
                    int[] sad = { 64, 62, 60, 57 };
                    for (int i = 0; i < sad.Length; i++)
                    {
                        float length = i == 3 ? 1.4f : 0.42f;
                        Horn(b, i * 0.4f, length, sad[i], 0.6f);
                        Horn(b, i * 0.4f, length, sad[i] - 12, 0.5f);
                    }
                    Horn(b, 1.2f, 1.4f, 52, 0.4f);
                    return Normalize(b, 0.65f);

                default:
                    return NewBuffer(0.05f);
            }
        }

        // ---------- Musik ----------

        // Berechnet ein Musikstück, das ohne Lücke wiederholt werden kann.
        // Jede Zahl ist eine Note (60 = mittleres C), 0 bedeutet Pause.
        // Eine Note dauert eine Achtel, ein Takt hat acht Achtel.
        public static float[] CreateMusic(Music music)
        {
            switch (music)
            {
                case Music.Menu:
                    return Compose(
                        84,
                        new[] { 45, 41, 48, 43, 45, 41, 43, 45 },
                        new[] { false, true, true, true, false, true, true, false },
                        new[]
                        {
                            69, 0, 0, 72, 0, 0, 76, 0,   74, 0, 72, 0, 69, 0, 0, 0,
                            67, 0, 0, 72, 0, 0, 76, 0,   74, 0, 0, 71, 0, 0, 0, 0,
                            69, 0, 0, 72, 0, 0, 81, 0,   79, 0, 77, 0, 76, 0, 72, 0,
                            74, 0, 0, 71, 0, 67, 0, 0,   69, 0, 0, 0, 0, 0, 0, 0
                        },
                        0);

                case Music.Battle:
                    return Compose(
                        138,
                        new[] { 40, 40, 36, 38, 40, 40, 36, 35 },
                        new[] { false, false, true, true, false, false, true, true },
                        new[]
                        {
                            64, 0, 67, 71, 0, 71, 69, 67,   66, 0, 67, 64, 0, 0, 59, 0,
                            60, 0, 64, 67, 0, 67, 66, 64,   62, 0, 66, 69, 0, 0, 0, 0,
                            64, 0, 67, 71, 0, 71, 74, 71,   69, 0, 71, 67, 0, 0, 64, 0,
                            72, 0, 71, 67, 0, 64, 67, 0,    66, 0, 63, 59, 0, 63, 66, 0
                        },
                        1);

                default:
                    return Compose(
                        156,
                        new[] { 38, 38, 39, 38, 34, 36, 39, 33 },
                        new[] { false, false, true, false, true, true, true, true },
                        new[]
                        {
                            62, 62, 0, 65, 62, 0, 69, 68,   69, 0, 65, 62, 0, 0, 57, 0,
                            63, 63, 0, 67, 63, 0, 70, 69,   67, 0, 65, 62, 0, 0, 0, 0,
                            70, 0, 69, 65, 0, 62, 65, 0,    72, 0, 70, 67, 0, 64, 67, 0,
                            75, 0, 74, 70, 0, 67, 63, 0,    73, 0, 69, 64, 0, 61, 57, 0
                        },
                        2);
            }
        }

        // Setzt Bass, Akkorde, Melodie und Schlagzeug zusammen.
        // energy: 0 = ruhig, 1 = Kampf, 2 = Endgegner
        private static float[] Compose(
            int bpm, int[] roots, bool[] major, int[] melody, int energy)
        {
            Random random = new Random(7);

            int step = MusicRate * 30 / bpm;
            int bars = roots.Length;
            float[] b = new float[step * 8 * bars];

            for (int bar = 0; bar < bars; bar++)
            {
                int root = roots[bar];
                int third = root + (major[bar] ? 4 : 3);
                int fifth = root + 7;
                int barStart = bar * 8 * step;

                // Leiser Akkord im Hintergrund
                foreach (int note in new[] { root + 12, third + 12, fifth + 12 })
                {
                    MusicNote(b, barStart, step * 8, note, Wave.Triangle, 0.075f, 0.12f, 0.6f);
                }

                for (int i = 0; i < 8; i++)
                {
                    int start = barStart + i * step;

                    if (energy == 0)
                    {
                        // Harfenartige Begleitung im Menü
                        int[] arpeggio =
                        {
                            root + 12, fifth + 12, root + 24, third + 24,
                            fifth + 24, third + 24, root + 24, fifth + 12
                        };
                        MusicNote(b, start, step * 3, arpeggio[i],
                            Wave.Triangle, 0.13f, 0.004f, 4f);

                        if (i == 0)
                        {
                            MusicNote(b, start, step * 7, root,
                                Wave.Triangle, 0.3f, 0.02f, 1.5f);
                            MusicKick(b, start, 0.35f);
                        }
                    }
                    else
                    {
                        // Treibender Bass im Kampf
                        int bass = (i == 3 || i == 6) ? root + 12 : root;
                        MusicNote(b, start, (int)(step * 0.9f), bass,
                            Wave.Saw, 0.2f, 0.004f, 2.2f);

                        // Schlagzeug
                        bool kick = energy == 1
                            ? (i == 0 || i == 3 || i == 4)
                            : (i % 2 == 0 || i == 7);

                        if (kick)
                        {
                            MusicKick(b, start, 0.6f);
                        }

                        if (i == 2 || i == 6)
                        {
                            MusicNoise(b, random, start, 0.16f, 0.24f, 0.5f);
                        }

                        MusicNoise(b, random, start, 0.035f, 0.09f, 1f);

                        if (energy == 2)
                        {
                            MusicNoise(b, random, start + step / 2, 0.03f, 0.06f, 1f);
                        }
                    }

                    // Melodie, klingt bis zur nächsten Note weiter
                    int index = bar * 8 + i;
                    int melodyNote = melody[index];

                    if (melodyNote > 0)
                    {
                        int length = 1;

                        while (length < 6 &&
                               index + length < melody.Length &&
                               melody[index + length] == 0)
                        {
                            length++;
                        }

                        Wave wave = energy == 0 ? Wave.Sine : Wave.Square;
                        float volume = energy == 0 ? 0.24f : 0.1f;

                        MusicNote(b, start, step * length, melodyNote,
                            wave, volume, 0.015f, 1.4f);

                        // Der Endgegner bekommt eine tiefe zweite Stimme
                        if (energy == 2)
                        {
                            MusicNote(b, start, step * length, melodyNote - 12,
                                Wave.Saw, 0.09f, 0.01f, 1.4f);
                        }
                    }
                }
            }

            return Normalize(b, 0.8f);
        }

        // ---------- Bausteine ----------

        private static float[] NewBuffer(float seconds)
        {
            return new float[(int)(seconds * SfxRate)];
        }

        // Rechnet eine Notennummer in eine Frequenz um
        private static float Frequency(int note)
        {
            return (float)(440.0 * Math.Pow(2.0, (note - 69) / 12.0));
        }

        // Liefert den Wert einer Wellenform, phase läuft von 0 bis 1
        private static float Sample(Wave wave, double phase)
        {
            double p = phase - Math.Floor(phase);

            switch (wave)
            {
                case Wave.Triangle:
                    return (float)(4.0 * Math.Abs(p - 0.5) - 1.0);
                case Wave.Square:
                    return p < 0.5 ? 0.7f : -0.7f;
                case Wave.Saw:
                    return (float)(2.0 * p - 1.0);
                default:
                    return (float)Math.Sin(p * 2.0 * Math.PI);
            }
        }

        // Lautstärkeverlauf: kurzes Einblenden, danach Ausklingen
        private static float Envelope(float t, float duration, float attack, float decay)
        {
            float fadeIn = attack <= 0f ? 1f : Math.Min(1f, t / attack);
            float fadeOut = (float)Math.Exp(-decay * t / duration);
            float end = Math.Min(1f, (duration - t) / (duration * 0.15f));

            return fadeIn * fadeOut * Math.Max(0f, end);
        }

        // Fügt einen Ton hinzu, der von einer Frequenz zur anderen gleitet
        private static void Tone(
            float[] b, float start, float duration, float from, float to,
            Wave wave, float volume, float attack, float decay)
        {
            int first = (int)(start * SfxRate);
            int count = (int)(duration * SfxRate);
            double phase = 0;

            for (int i = 0; i < count && first + i < b.Length; i++)
            {
                float t = (float)i / SfxRate;
                phase += (from + (to - from) * i / count) / SfxRate;

                b[first + i] +=
                    Sample(wave, phase) * volume * Envelope(t, duration, attack, decay);
            }
        }

        // Fügt gefiltertes Rauschen hinzu, zum Beispiel für Wind oder Explosionen
        private static void Noise(
            float[] b, Random random, float start, float duration,
            float filterFrom, float filterTo, float volume, float attack, float decay)
        {
            int first = (int)(start * SfxRate);
            int count = (int)(duration * SfxRate);
            float low = 0f;

            for (int i = 0; i < count && first + i < b.Length; i++)
            {
                float t = (float)i / SfxRate;
                float cutoff = filterFrom + (filterTo - filterFrom) * i / count;
                float amount = 1f - (float)Math.Exp(-2.0 * Math.PI * cutoff / SfxRate);

                low += ((float)random.NextDouble() * 2f - 1f - low) * amount;

                // Dumpfes Rauschen ist leiser und wird deshalb verstärkt
                float gain = 1f / (float)Math.Sqrt(amount + 0.02f);

                b[first + i] +=
                    low * gain * 0.6f * volume * Envelope(t, duration, attack, decay);
            }
        }

        // Metallischer Glockenklang
        private static void Bell(
            float[] b, float start, float duration, float frequency, float volume)
        {
            Tone(b, start, duration, frequency, frequency, Wave.Sine, volume, 0.002f, 4f);
            Tone(b, start, duration * 0.7f, frequency * 2.76f, frequency * 2.76f,
                Wave.Sine, volume * 0.4f, 0.001f, 5f);
            Tone(b, start, duration * 0.4f, frequency * 5.4f, frequency * 5.4f,
                Wave.Sine, volume * 0.2f, 0.001f, 6f);
        }

        // Weicher Hornklang
        private static void Horn(
            float[] b, float start, float duration, int note, float volume)
        {
            float f = Frequency(note);

            Tone(b, start, duration, f, f, Wave.Triangle, volume, 0.03f, 1f);
            Tone(b, start, duration, f * 1.003f, f * 1.003f, Wave.Saw, volume * 0.3f, 0.05f, 1.6f);
            Tone(b, start, duration, f * 2f, f * 2f, Wave.Sine, volume * 0.25f, 0.04f, 1.4f);
        }

        // Knurren und Brüllen durch schnell schwankende Lautstärke
        private static void Growl(
            float[] b, Random random, float start, float duration,
            float from, float to, float roughness)
        {
            float[] voice = new float[b.Length];

            Tone(voice, start, duration, from, to, Wave.Saw, 0.8f, 0.05f, 1.4f);
            Tone(voice, start, duration, from * 1.51f, to * 1.49f, Wave.Saw, 0.4f, 0.05f, 1.4f);
            Noise(voice, random, start, duration, 900, 300, 0.5f, 0.05f, 1.6f);

            float low = 0f;

            for (int i = 0; i < b.Length; i++)
            {
                float t = (float)i / SfxRate;
                float flutter = 0.65f + 0.35f * (float)Math.Sin(2 * Math.PI * roughness * t);

                low += (voice[i] - low) * 0.16f;
                b[i] += low * flutter;
            }
        }

        // Musiknote. Das Ende läuft in den Anfang hinein, damit die Schleife nahtlos ist.
        private static void MusicNote(
            float[] b, int start, int length, int note,
            Wave wave, float volume, float attack, float decay)
        {
            float duration = (float)length / MusicRate;
            double stepSize = Frequency(note) / MusicRate;
            double phase = 0;
            float low = 0f;

            for (int i = 0; i < length; i++)
            {
                phase += stepSize;

                // Leichter Tiefpass nimmt den harten Wellenformen die Schärfe
                low += (Sample(wave, phase) - low) * 0.45f;

                b[(start + i) % b.Length] +=
                    low * volume * Envelope((float)i / MusicRate, duration, attack, decay);
            }
        }

        private static void MusicKick(float[] b, int start, float volume)
        {
            int length = MusicRate / 5;
            double phase = 0;

            for (int i = 0; i < length; i++)
            {
                float t = (float)i / length;
                phase += (45 + 95 * Math.Exp(-9 * t)) / MusicRate;

                b[(start + i) % b.Length] +=
                    Sample(Wave.Sine, phase) * volume * (float)Math.Exp(-5 * t) * (1f - t);
            }
        }

        // Kleine Trommel und Becken, brightness 1 klingt am hellsten
        private static void MusicNoise(
            float[] b, Random random, int start, float duration, float volume, float brightness)
        {
            int length = (int)(duration * MusicRate);
            float last = 0f;

            for (int i = 0; i < length; i++)
            {
                float t = (float)i / length;
                float white = (float)random.NextDouble() * 2f - 1f;
                float value = white - last * brightness;
                last = white;

                b[(start + i) % b.Length] +=
                    value * volume * (float)Math.Exp(-5 * t) * (1f - t);
            }
        }

        // Bringt alle Werte auf die gewünschte Lautstärke
        private static float[] Normalize(float[] b, float peak)
        {
            float max = 0.0001f;

            foreach (float value in b)
            {
                max = Math.Max(max, Math.Abs(value));
            }

            for (int i = 0; i < b.Length; i++)
            {
                b[i] = b[i] / max * peak;
            }

            return b;
        }
    }
}
