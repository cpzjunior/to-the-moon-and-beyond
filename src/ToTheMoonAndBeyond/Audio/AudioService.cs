using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using ToTheMoonAndBeyond.Settings;

namespace ToTheMoonAndBeyond.Audio;

/// <summary>Every sound effect of the game.</summary>
public enum SoundCue
{
    /// <summary>A plain bounce: a springy "boing".</summary>
    Bounce,

    /// <summary>A Super Bounce; the pitch rises with the chain.</summary>
    SuperBounce,

    /// <summary>A bounce on a booster.</summary>
    Booster,

    /// <summary>A fragile meteor breaks.</summary>
    Break,

    /// <summary>A bounce on ice.</summary>
    Ice,

    /// <summary>The bounce button was pressed too early.</summary>
    Mistimed,

    /// <summary>The cheese is about to escape.</summary>
    Warning,

    /// <summary>The explorer falls, or the cheese is lost.</summary>
    Defeat,

    /// <summary>The cheese is caught, or a record is beaten.</summary>
    Victory,

    /// <summary>A countdown beep (3, 2, 1).</summary>
    Countdown,

    /// <summary>The start signal.</summary>
    Go,

    /// <summary>Menu selection moved or value changed.</summary>
    MenuMove,

    /// <summary>Menu item activated.</summary>
    MenuConfirm,

    /// <summary>Going back, or a disabled item.</summary>
    MenuBack,
}

/// <summary>
/// Plays the synthesized sound effects. Master volume goes to MonoGame's global
/// <c>SoundEffect.MasterVolume</c> (shared with the music); the effects volume is applied per sound.
/// </summary>
public sealed class AudioService : IDisposable
{
    private readonly Dictionary<SoundCue, SoundEffect> _effects = new();
    private float _sfxVolume = 1f;

    /// <summary>Synthesizes every effect. On machines without audio, the service stays silent.</summary>
    public AudioService()
    {
        try
        {
            // A spring stretches: the pitch slides up. It plays about once per second, so it is quiet.
            Add(SoundCue.Bounce, ToneGenerator.Generate(180f, 420f, 0.11f, Waveform.Triangle, 0.3f));
            Add(SoundCue.SuperBounce, ToneGenerator.Generate(330f, 990f, 0.2f, Waveform.Triangle, 0.38f));
            Add(SoundCue.Booster, ToneGenerator.Generate(160f, 760f, 0.26f, Waveform.Square, 0.12f));

            // Rock crumbling is low noise; ice is a thin, high glide.
            Add(SoundCue.Break, ToneGenerator.Generate(900f, 150f, 0.22f, Waveform.Noise, 0.35f));
            Add(SoundCue.Ice, ToneGenerator.Generate(1200f, 900f, 0.12f, Waveform.Triangle, 0.16f));
            Add(SoundCue.Mistimed, ToneGenerator.Generate(170f, 120f, 0.1f, Waveform.Square, 0.1f));
            Add(SoundCue.Warning, ToneGenerator.Generate(660f, 520f, 0.3f, Waveform.Triangle, 0.35f));
            Add(SoundCue.Defeat, ToneGenerator.Generate(440f, 90f, 0.7f, Waveform.Triangle, 0.35f));
            Add(SoundCue.Victory, ToneGenerator.Generate(392f, 1175f, 0.6f));
            Add(SoundCue.Countdown, ToneGenerator.Generate(523f, 523f, 0.12f, Waveform.Triangle, 0.3f));
            Add(SoundCue.Go, ToneGenerator.Generate(784f, 784f, 0.3f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuMove, ToneGenerator.Generate(520f, 520f, 0.03f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuConfirm, ToneGenerator.Generate(660f, 990f, 0.09f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuBack, ToneGenerator.Generate(440f, 300f, 0.08f, Waveform.Triangle, 0.35f));
        }
        catch (Exception)
        {
            // No audio device (e.g. OpenAL missing): run silently instead of crashing.
            Dispose();
        }
    }

    /// <summary>Applies the volumes chosen in the options.</summary>
    /// <param name="settings">Current settings.</param>
    public void ApplySettings(GameSettings settings)
    {
        if (_effects.Count == 0)
        {
            return;
        }

        SoundEffect.MasterVolume = settings.MasterVolume / (float)GameSettings.MaxVolume;
        _sfxVolume = settings.SfxVolume / (float)GameSettings.MaxVolume;
    }

    /// <summary>Plays an effect.</summary>
    /// <param name="cue">Which effect.</param>
    /// <param name="pitch">-1 (one octave down) to 1 (one octave up).</param>
    /// <param name="pan">-1 (left speaker) to 1 (right speaker).</param>
    /// <param name="volume">Extra volume factor (0 to 1).</param>
    public void Play(SoundCue cue, float pitch = 0f, float pan = 0f, float volume = 1f)
    {
        if (_sfxVolume <= 0f || !_effects.TryGetValue(cue, out var effect))
        {
            return;
        }

        effect.Play(_sfxVolume * Math.Clamp(volume, 0f, 1f), Math.Clamp(pitch, -1f, 1f), Math.Clamp(pan, -1f, 1f));
    }

    /// <summary>Releases the sound buffers.</summary>
    public void Dispose()
    {
        foreach (var effect in _effects.Values)
        {
            effect.Dispose();
        }

        _effects.Clear();
    }

    /// <summary>Wraps PCM bytes into a MonoGame sound.</summary>
    private void Add(SoundCue cue, byte[] pcm) =>
        _effects[cue] = new SoundEffect(pcm, ToneGenerator.SampleRate, AudioChannels.Mono);
}
