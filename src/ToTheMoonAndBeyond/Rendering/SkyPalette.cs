using Microsoft.Xna.Framework;
using ToTheMoonAndBeyond.Core.Progression;

namespace ToTheMoonAndBeyond.Rendering;

/// <summary>
/// Colors of the space around a climb. The sky blends from <paramref name="Low"/> near the
/// ground to <paramref name="High"/> far above, so the background itself shows progress.
/// </summary>
/// <param name="Low">Sky near the surface of the Moon.</param>
/// <param name="High">Sky far above.</param>
/// <param name="Glow">Lighter tone at the bottom of the screen.</param>
/// <param name="Rock">Plain meteors.</param>
public sealed record SkyPalette(Color Low, Color High, Color Glow, Color Rock)
{
    /// <summary>Colors of a stage, or of the endless climb when it is null.</summary>
    /// <param name="stage">Which stage.</param>
    public static SkyPalette Of(StageId? stage) => stage switch
    {
        StageId.Tranquility => new SkyPalette(new Color(26, 30, 62), new Color(12, 14, 36), new Color(70, 76, 120), new Color(168, 168, 180)),
        StageId.CrumbleBelt => new SkyPalette(new Color(48, 30, 40), new Color(24, 14, 26), new Color(112, 68, 66), new Color(170, 158, 152)),
        StageId.IceTrail => new SkyPalette(new Color(14, 44, 66), new Color(8, 18, 42), new Color(48, 104, 128), new Color(150, 164, 180)),
        StageId.DriftOrbit => new SkyPalette(new Color(40, 24, 66), new Color(18, 10, 40), new Color(98, 58, 130), new Color(164, 154, 184)),
        StageId.DeepSpace => new SkyPalette(new Color(14, 14, 28), new Color(4, 4, 12), new Color(44, 34, 66), new Color(142, 142, 158)),
        _ => new SkyPalette(new Color(26, 30, 62), new Color(6, 6, 18), new Color(66, 62, 110), new Color(164, 164, 178)),
    };
}
