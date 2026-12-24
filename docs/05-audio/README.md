| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Audio

There are **no audio files**. Effects and music are computed when the game starts.

## Effects

`ToneGenerator.Generate` slides a wave from one frequency to another, shapes its volume with an envelope (a quick attack
avoids clicks) and converts it to 16-bit PCM.

| Cue | Recipe | Why |
|---|---|---|
| `Bounce` | Triangle, 180 to 420 Hz, 0.11 s | A spring stretching; soft, because it plays all the time |
| `SuperBounce` | Triangle, 330 to 990 Hz, 0.2 s | Brighter, and its pitch rises with the chain |
| `Booster` | Square, 160 to 760 Hz | Buzzy and strong |
| `Break` | Falling noise | Rock crumbling |
| `Ice` | Triangle, 1200 to 900 Hz | Thin and glassy |
| `Mistimed` | Low square buzz | "No" without being harsh |

`ClimbScene` also pans each sound to the side where it happens.

## Music

`MenuTheme` is an original 16-bar **waltz** at 92 BPM. Three beats per bar sway, like floating. The melody uses only the C
major pentatonic scale (C D E G A), nothing goes above G5, and a middle section rests without drums. The notes are data, and
`SongRenderer` turns them into sound, softens the highs and wraps the tail so the loop has no seam.

`MusicTests` checks the scale, the highest note, the length and the volume. Music plays on menus and while paused.
