using System.Collections.Generic;

namespace ToTheMoonAndBeyond.Audio.Music;

/// <summary>
/// The menu music: an original 16-bar loop composed for this game, a slow, weightless waltz.
/// </summary>
/// <remarks>
/// Choices that keep it pleasant for hours:
/// <list type="bullet">
/// <item>Three beats per bar at 92 BPM: a waltz sways, like someone floating in low gravity.</item>
/// <item>Melody only on the C major pentatonic scale (C D E G A): no clashing notes.</item>
/// <item>Long notes and rests: space is mostly empty.</item>
/// <item>Nothing above G5 (784 Hz): no piercing highs.</item>
/// <item>A middle section without drums gives the ear a break.</item>
/// </list>
/// </remarks>
public static class MenuTheme
{
    /// <summary>Highest MIDI note any instrument may use (G5).</summary>
    public const int HighestNote = 79;

    /// <summary>Beats in a bar: three, because it is a waltz.</summary>
    public const int BeatsPerBar = 3;

    /// <summary>Pitch classes of the C major pentatonic scale (C=0, D=2, E=4, G=7, A=9).</summary>
    public static readonly int[] MelodyScale = { 0, 2, 4, 7, 9 };

    // Chords as (bass root, arpeggio notes from low to high); MIDI numbers.
    private static readonly (int Bass, int[] Arp) Cmaj7 = (48, new[] { 55, 59, 64 });
    private static readonly (int Bass, int[] Arp) Em7 = (40, new[] { 55, 59, 62 });
    private static readonly (int Bass, int[] Arp) Fmaj7 = (41, new[] { 57, 60, 64 });
    private static readonly (int Bass, int[] Arp) G = (43, new[] { 55, 59, 62 });
    private static readonly (int Bass, int[] Arp) Am7 = (45, new[] { 55, 60, 64 });
    private static readonly (int Bass, int[] Arp) Dm7 = (38, new[] { 53, 57, 60 });

    /// <summary>Builds the song.</summary>
    public static Song Create()
    {
        var chords = new[]
        {
            Cmaj7, Em7, Fmaj7, G, // A
            Cmaj7, Em7, Fmaj7, G, // A'
            Am7, Em7, Fmaj7, Dm7, // B: contrast, no drum
            Cmaj7, Am7, Fmaj7, G, // A''
        };

        // Melody per bar: (MIDI note or 0 for a rest, length in beats). Each bar sums to 3 beats.
        var melody = new (int Midi, float Beats)[][]
        {
            new[] { (67, 2f), (72, 1f) },
            new[] { (76, 3f) },
            new[] { (74, 1f), (72, 1f), (69, 1f) },
            new[] { (67, 2f), (0, 1f) },

            new[] { (67, 1f), (72, 1f), (74, 1f) },
            new[] { (79, 2f), (76, 1f) },
            new[] { (72, 1.5f), (74, 0.5f), (72, 1f) },
            new[] { (74, 3f) },

            new[] { (0, 1f), (69, 1f), (72, 1f) },
            new[] { (67, 3f) },
            new[] { (0, 1f), (69, 1f), (67, 1f) },
            new[] { (62, 2f), (64, 1f) },

            new[] { (67, 2f), (72, 1f) },
            new[] { (76, 2f), (74, 1f) },
            new[] { (72, 1f), (69, 1f), (72, 1f) },
            new[] { (67, 2f), (0, 1f) },
        };

        var notes = new List<Note>();
        for (var bar = 0; bar < chords.Length; bar++)
        {
            var start = bar * BeatsPerBar;
            var chord = chords[bar];
            var isContrastSection = bar is >= 8 and < 12;

            // One long bass note per bar; the chord answers on the way up and down, like a bounce.
            notes.Add(new Note(Instrument.Bass, chord.Bass, start, 2.6f));
            var pattern = new[] { 0, 1, 2, 2, 1, 0 };
            for (var i = 0; i < pattern.Length; i++)
            {
                notes.Add(new Note(Instrument.Arpeggio, chord.Arp[pattern[i]], start + i * 0.5f, 0.45f));
            }

            if (!isContrastSection)
            {
                notes.Add(new Note(Instrument.Kick, 0, start, 0.5f));
            }

            var beat = (float)start;
            foreach (var (midi, length) in melody[bar])
            {
                if (midi > 0)
                {
                    notes.Add(new Note(Instrument.Lead, midi, beat, length));
                }

                beat += length;
            }
        }

        return new Song(92f, chords.Length * BeatsPerBar, notes);
    }
}
