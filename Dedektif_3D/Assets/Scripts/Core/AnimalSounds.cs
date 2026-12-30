using System.Collections.Generic;
using UnityEngine;

namespace Dedektif3D.Core
{
    /// <summary>
    /// Hayvan sesleri kodla sentezlenir (dosya yok): havlama, miyavlama, gıdaklama, horoz ötüşü, güvercin guruldaması,
    /// kişneme, böğürme, kanat çırpma. Her ses bir kez üretilir, önbellekte tutulur.
    /// </summary>
    public static class AnimalSounds
    {
        const int Rate = 22050;
        static readonly Dictionary<string, AudioClip> Cache = new Dictionary<string, AudioClip>();
        static readonly System.Random Rng = new System.Random(11);

        public static AudioClip Get(string kind)
        {
            if (Cache.TryGetValue(kind, out var c) && c != null) return c;
            float[] d = kind switch
            {
                "bark" => Bark(), "meow" => Meow(), "purr" => Purr(), "cluck" => Cluck(), "crow" => Crow(), "coo" => Coo(),
                "neigh" => Neigh(), "snort" => Snort(), "moo" => Moo(), "flap" => Flap(), "whine" => Whine(),
                "kids" => Kids(), "owl" => Owl(), "twig" => Twig(), "call" => Call(), _ => new float[Rate / 10],
            };
            c = AudioClip.Create("Hayvan_" + kind, d.Length, 1, Rate, false);
            c.SetData(d, 0);
            Cache[kind] = c;
            return c;
        }

        static float N() => (float)(Rng.NextDouble() * 2.0 - 1.0);
        static float Env(float t, float a, float r, float len) => t < a ? t / a : Mathf.Exp(-(t - a) / r) * (t < len ? 1f : 0f);

        /// <summary>Kaynak frekans eğrisinden harmonikli ses (vokal benzeri), gürültü katkısıyla.</summary>
        static void Voice(float[] d, int start, float len, System.Func<float, float> freq, float noise, float[] harm, float amp, float attack = 0.02f, float release = 0.12f)
        {
            double ph = 0;
            int n = Mathf.Min(d.Length - start, (int)(len * Rate));
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                ph += 2 * Mathf.PI * freq(t / len) / Rate;
                float s = 0;
                for (int h = 0; h < harm.Length; h++) s += harm[h] * Mathf.Sin((float)(ph * (h + 1)));
                s += N() * noise;
                float e = t < attack ? t / attack : t > len - release ? Mathf.Max(0, (len - t) / release) : 1f;
                d[start + i] += s * e * amp;
            }
        }

        static float[] Bark()
        {
            var d = new float[(int)(Rate * 0.9f)];
            foreach (var st in new[] { 0f, 0.32f })
                Voice(d, (int)(st * Rate), 0.18f, u => Mathf.Lerp(520, 330, u) + Mathf.Sin(u * 40) * 30, 0.35f, new[] { 1f, 0.6f, 0.45f, 0.25f, 0.15f }, 0.35f, 0.008f, 0.1f);
            return d;
        }

        static float[] Whine()
        {
            var d = new float[(int)(Rate * 0.7f)];
            Voice(d, 0, 0.65f, u => 900 + Mathf.Sin(u * 18) * 80 - u * 200, 0.05f, new[] { 1f, 0.3f }, 0.18f, 0.05f, 0.2f);
            return d;
        }

        static float[] Meow()
        {
            var d = new float[(int)(Rate * 0.75f)];
            Voice(d, 0, 0.7f, u => u < 0.35f ? Mathf.Lerp(480, 820, u / 0.35f) : Mathf.Lerp(820, 430, (u - 0.35f) / 0.65f) + Mathf.Sin(u * 60) * 12, 0.04f, new[] { 1f, 0.7f, 0.4f, 0.25f }, 0.22f, 0.04f, 0.2f);
            return d;
        }

        static float[] Purr()
        {
            var d = new float[(int)(Rate * 1.6f)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float pulse = Mathf.Pow(Mathf.Max(0, Mathf.Sin(t * 2 * Mathf.PI * 26)), 3);
                d[i] = (N() * 0.6f + Mathf.Sin(t * 2 * Mathf.PI * 52) * 0.4f) * pulse * 0.12f * Mathf.Min(1, t * 4) * Mathf.Min(1, (1.6f - t) * 4);
            }
            return d;
        }

        static float[] Cluck()
        {
            var d = new float[(int)(Rate * 0.8f)];
            float[] at = { 0f, 0.16f, 0.29f, 0.5f };
            foreach (var st in at)
                Voice(d, (int)(st * Rate), 0.07f, u => 420 - u * 120, 0.25f, new[] { 1f, 0.5f, 0.35f }, 0.28f, 0.005f, 0.05f);
            return d;
        }

        static float[] Crow()
        {
            var d = new float[(int)(Rate * 1.6f)];
            Voice(d, 0, 0.18f, u => 650 + u * 150, 0.15f, new[] { 1f, 0.6f, 0.4f }, 0.25f);
            Voice(d, (int)(0.2f * Rate), 0.22f, u => 780, 0.15f, new[] { 1f, 0.6f, 0.4f }, 0.25f);
            Voice(d, (int)(0.45f * Rate), 1.0f, u => Mathf.Lerp(900, 600, u) + Mathf.Sin(u * 70) * 25, 0.18f, new[] { 1f, 0.6f, 0.4f, 0.2f }, 0.25f, 0.03f, 0.3f);
            return d;
        }

        static float[] Coo()
        {
            var d = new float[(int)(Rate * 1.2f)];
            Voice(d, 0, 0.35f, u => 260 + Mathf.Sin(u * Mathf.PI) * 40, 0.02f, new[] { 1f, 0.2f }, 0.22f, 0.06f, 0.15f);
            Voice(d, (int)(0.45f * Rate), 0.6f, u => 240 + Mathf.Sin(u * 14) * 18, 0.02f, new[] { 1f, 0.2f }, 0.22f, 0.06f, 0.25f);
            return d;
        }

        static float[] Neigh()
        {
            var d = new float[(int)(Rate * 1.5f)];
            Voice(d, 0, 1.35f, u => Mathf.Lerp(950, 380, u) + Mathf.Sin(u * 180) * 60 * (1 - u), 0.2f, new[] { 1f, 0.7f, 0.5f, 0.3f, 0.2f }, 0.18f, 0.05f, 0.4f);
            return d;
        }

        static float[] Snort()
        {
            var d = new float[(int)(Rate * 0.5f)];
            for (int i = 0; i < d.Length; i++) { float t = i / (float)Rate; d[i] = N() * Env(t, 0.02f, 0.12f, 0.5f) * 0.3f; }
            return d;
        }

        static float[] Moo()
        {
            var d = new float[(int)(Rate * 1.8f)];
            Voice(d, 0, 1.7f, u => Mathf.Lerp(150, 115, u) + Mathf.Sin(u * 9) * 6, 0.04f, new[] { 1f, 0.8f, 0.6f, 0.45f, 0.3f, 0.2f }, 0.18f, 0.15f, 0.5f);
            return d;
        }

        /// <summary>Uzaktan çocuk gülüşmeleri ve bağırışları: tiz, kısa heceler üst üste.</summary>
        static float[] Kids()
        {
            var d = new float[(int)(Rate * 3.2f)];
            for (int k = 0; k < 16; k++)
            {
                float st = (float)Rng.NextDouble() * 2.8f, f0 = 380 + (float)Rng.NextDouble() * 320, len = 0.09f + (float)Rng.NextDouble() * 0.14f;
                bool rise = Rng.NextDouble() > 0.5;
                Voice(d, (int)(st * Rate), len, u => f0 * (rise ? 1f + u * 0.3f : 1.2f - u * 0.3f), 0.12f, new[] { 1f, 0.55f, 0.35f, 0.2f }, 0.09f, 0.01f, 0.04f);
            }
            return d;
        }

        static float[] Owl()
        {
            var d = new float[(int)(Rate * 1.6f)];
            Voice(d, 0, 0.32f, u => 390 - u * 30, 0.02f, new[] { 1f, 0.15f }, 0.25f, 0.05f, 0.15f);
            Voice(d, (int)(0.55f * Rate), 0.6f, u => 370 + Mathf.Sin(u * 30) * 8 - u * 40, 0.02f, new[] { 1f, 0.15f }, 0.25f, 0.06f, 0.3f);
            return d;
        }

        static float[] Twig()
        {
            var d = new float[(int)(Rate * 0.35f)];
            foreach (var st in new[] { 0f, 0.07f, 0.11f })
                for (int i = 0; i < Rate * 0.03f; i++) { int j = (int)(st * Rate) + i; if (j < d.Length) d[j] += N() * Mathf.Exp(-i / (Rate * 0.006f)) * 0.7f; }
            return d;
        }

        /// <summary>Uzaktan seslenen biri: "De-dek-tif Bey!" ritminde üç yükselen hece.</summary>
        static float[] Call()
        {
            var d = new float[(int)(Rate * 1.4f)];
            float[] st = { 0f, 0.18f, 0.36f, 0.62f }; float[] f = { 190, 215, 240, 205 }; float[] ln = { 0.14f, 0.14f, 0.2f, 0.35f };
            for (int i = 0; i < 4; i++) { float fi = f[i]; Voice(d, (int)(st[i] * Rate), ln[i], u => fi + u * 20, 0.08f, new[] { 1f, 0.7f, 0.5f, 0.35f, 0.2f }, 0.2f, 0.02f, 0.06f); }
            return d;
        }

        static float[] Flap()
        {
            var d = new float[(int)(Rate * 0.7f)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float beat = Mathf.Pow(Mathf.Max(0, Mathf.Sin(t * 2 * Mathf.PI * 11)), 4);
                d[i] = N() * beat * 0.35f * Mathf.Max(0, 1 - t / 0.7f);
            }
            return d;
        }
    }
}
