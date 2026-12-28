using System;
using System.Collections.Generic;
using System.IO;
using Adk360.Platform;

namespace BtnnBrew;

// UI sounds, synthesized as small WAVs in code (same tones as the web
// prototype's WebAudio version) and played through the kit's Sound player.
// Packs: Premium (soft sine), Classic (triangle blips), Minimal (tiny ticks),
// Off. Everything is best-effort: if audio is unavailable, the dashboard
// simply stays silent.
static class Sounds
{
    public static int Pack; // index into Data.SoundPacks
    static readonly Dictionary<string, Sound?> Cache = new();

    public static void Play(string kind)
    {
        if (Data.SoundPacks[Pack] == "Off") return;
        try
        {
            string key = Pack + ":" + kind;
            if (!Cache.TryGetValue(key, out Sound? sound))
            {
                sound = Sound.FromWav(Render(kind));
                Cache[key] = sound;
            }
            sound?.Play();
        }
        catch
        {
            // Audio must never take the dashboard down.
        }
    }

    // One tone: glide from f0 to f1 over dur seconds, starting at delay.
    readonly record struct Tone(double F0, double F1, double Dur, double Delay, double Vol);

    static Tone[] Score(string kind)
    {
        string pack = Data.SoundPacks[Pack];
        return kind switch
        {
            "move" => pack switch
            {
                "Premium" => new[] { new Tone(660, 880, .09, 0, .35) },
                "Classic" => new[] { new Tone(520, 520, .06, 0, .4) },
                _ => new[] { new Tone(900, 900, .03, 0, .2) },
            },
            "select" => new[] { new Tone(587, 587, .10, 0, .4), new Tone(880, 880, .16, .07, .4) },
            "back" => new[] { new Tone(660, 440, .13, 0, .35) },
            "tab" => new[] { new Tone(494, 740, .11, 0, .32) },
            "toggle" => new[] { new Tone(740, 990, .08, 0, .35) },
            "launch" => new[]
            {
                new Tone(392, 392, .14, 0, .4), new Tone(587, 587, .14, .10, .4),
                new Tone(784, 1047, .30, .20, .45),
            },
            "boot" => new[]
            {
                new Tone(262, 262, .5, 0, .3), new Tone(392, 392, .5, .14, .3),
                new Tone(523, 523, .6, .28, .35), new Tone(784, 784, .9, .42, .35),
            },
            _ => Array.Empty<Tone>(),
        };
    }

    static byte[] Render(string kind)
    {
        const int rate = 48000;
        Tone[] tones = Score(kind);
        double total = 0;
        foreach (Tone t in tones) total = Math.Max(total, t.Delay + t.Dur);
        int samples = Math.Max(1, (int)(total * rate));
        var pcm = new short[samples];
        bool triangle = Data.SoundPacks[Pack] == "Classic";
        foreach (Tone t in tones)
        {
            int start = (int)(t.Delay * rate);
            int count = (int)(t.Dur * rate);
            double phase = 0;
            for (int i = 0; i < count && start + i < samples; i++)
            {
                double p = (double)i / count;
                double freq = t.F0 * Math.Pow(t.F1 / t.F0, p);
                phase += 2 * Math.PI * freq / rate;
                double wave = triangle
                    ? 2 * Math.Abs(2 * (phase / (2 * Math.PI) - Math.Floor(phase / (2 * Math.PI) + .5))) - 1
                    : Math.Sin(phase);
                double env = Math.Min(1, i / (rate * .012)) * Math.Pow(1 - p, 1.6);
                double v = pcm[start + i] / 32768.0 + wave * env * t.Vol;
                pcm[start + i] = (short)(Math.Clamp(v, -1, 1) * 32767);
            }
        }
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        int dataBytes = samples * 2;
        w.Write("RIFF"u8); w.Write(36 + dataBytes); w.Write("WAVE"u8);
        w.Write("fmt "u8); w.Write(16); w.Write((short)1); w.Write((short)1);
        w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data"u8); w.Write(dataBytes);
        foreach (short s in pcm) w.Write(s);
        w.Flush();
        return ms.ToArray();
    }
}
