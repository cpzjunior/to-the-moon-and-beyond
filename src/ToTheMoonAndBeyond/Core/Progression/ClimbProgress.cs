using System;
using System.Collections.Generic;
using System.Linq;
using ToTheMoonAndBeyond.Core.Events;

namespace ToTheMoonAndBeyond.Core.Progression;

/// <summary>Best result in one stage.</summary>
public sealed class StageRecord
{
    /// <summary>Most stars earned (1 to 3).</summary>
    public int Stars { get; set; }

    /// <summary>Fastest catch, in seconds.</summary>
    public float BestSeconds { get; set; }
}

/// <summary>What a climb changed in the progress, for the result screen.</summary>
/// <param name="Stars">Stars of this climb (0 when the cheese got away or in an endless climb).</param>
/// <param name="IsNewRecord">True if it beat the best time or the best altitude.</param>
/// <param name="UnlockedStage">Stage opened by this climb, or null.</param>
public sealed record ClimbReward(int Stars, bool IsNewRecord, StageId? UnlockedStage);

/// <summary>Everything the game remembers about the player's climbs. Saved as JSON.</summary>
public sealed class ClimbProgress
{
    /// <summary>Best results of the stages already won.</summary>
    public Dictionary<StageId, StageRecord> Stages { get; set; } = new();

    /// <summary>Highest endless climb, in meters.</summary>
    public int EndlessBestMeters { get; set; }

    /// <summary>Stars earned in all stages.</summary>
    public int TotalStars => Stages.Values.Sum(record => record.Stars);

    /// <summary>A stage opens when the previous one is won; the first is always open.</summary>
    /// <param name="stage">Which stage.</param>
    public bool IsUnlocked(StageId stage) => stage == StageId.Tranquility || Stages.ContainsKey(stage - 1);

    /// <summary>Best result of a stage, or null if it was never won.</summary>
    /// <param name="stage">Which stage.</param>
    public StageRecord? RecordOf(StageId stage) => Stages.GetValueOrDefault(stage);

    /// <summary>Registers an adventure climb. Stars and time only ever improve.</summary>
    /// <param name="stage">Stage played.</param>
    /// <param name="result">Result of the climb.</param>
    public ClimbReward SubmitStage(Stage stage, ClimbResult result)
    {
        if (!result.IsVictory)
        {
            return new ClimbReward(0, false, null);
        }

        var stars = stage.StarsFor(result.Seconds);
        var previous = RecordOf(stage.Id);
        var isRecord = previous is null || result.Seconds < previous.BestSeconds;
        Stages[stage.Id] = new StageRecord
        {
            Stars = Math.Max(stars, previous?.Stars ?? 0),
            BestSeconds = isRecord ? result.Seconds : previous!.BestSeconds,
        };

        // Only the first victory opens something.
        var unlocked = previous is null ? StageCatalog.After(stage.Id)?.Id : null;
        return new ClimbReward(stars, isRecord, unlocked);
    }

    /// <summary>Registers an endless climb.</summary>
    /// <param name="result">Result of the climb.</param>
    public ClimbReward SubmitEndless(ClimbResult result)
    {
        var isRecord = result.Meters > EndlessBestMeters;
        EndlessBestMeters = Math.Max(EndlessBestMeters, result.Meters);
        return new ClimbReward(0, isRecord, null);
    }

    /// <summary>Forgets everything (the "reset progress" option).</summary>
    public void Reset()
    {
        Stages.Clear();
        EndlessBestMeters = 0;
    }

    /// <summary>Fixes values that may have been hand-edited or saved by another version.</summary>
    public void Sanitize()
    {
        Stages ??= new Dictionary<StageId, StageRecord>();
        foreach (var (stage, record) in Stages.ToArray())
        {
            if (!Enum.IsDefined(stage) || record is null || !float.IsFinite(record.BestSeconds) || record.BestSeconds <= 0f)
            {
                Stages.Remove(stage);
                continue;
            }

            record.Stars = Math.Clamp(record.Stars, 1, 3);
        }

        EndlessBestMeters = Math.Max(0, EndlessBestMeters);
    }
}
