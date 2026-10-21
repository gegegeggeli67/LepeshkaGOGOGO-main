using System.Collections.Generic;
using UnityEngine;

public static class LepeshkaProceduralAudio
{
    private static readonly Dictionary<int, AudioClip> Clips = new Dictionary<int, AudioClip>();
    private const int SampleRate = 44100;

    public static void PlayTone(AudioSource source, float frequency, float duration, float volume)
    {
        if (source == null || frequency <= 0f || duration <= 0f)
        {
            return;
        }

        int key = Mathf.RoundToInt(frequency * 10f) * 1000 + Mathf.RoundToInt(duration * 1000f);
        if (!Clips.TryGetValue(key, out AudioClip clip) || clip == null)
        {
            clip = CreateTone(frequency, duration);
            Clips[key] = clip;
        }

        source.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    private static AudioClip CreateTone(float frequency, float duration)
    {
        int sampleCount = Mathf.Max(1, Mathf.CeilToInt(SampleRate * duration));
        AudioClip clip = AudioClip.Create("Lepeshka procedural tone", sampleCount, 1, SampleRate, false);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float time = i / (float)SampleRate;
            float envelope = Mathf.Pow(1f - i / (float)sampleCount, 2f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * time) * envelope * 0.35f;
        }
        clip.SetData(samples, 0);
        return clip;
    }
}
