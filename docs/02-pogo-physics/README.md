| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. Pogo physics

## The life of a frame

1. `MoonGame` runs a **fixed step** of 1/60 s.
2. The controller returns an `ExplorerCommand`.
3. `Climb.Update` judges the button, moves the explorer, looks for a landing, updates the peak and checks the endings.
4. Events become sounds and particles; then the scene is drawn.

## The jump

`Explorer.Step` uses **semi-implicit Euler**: speed first, then position with the new speed.

```csharp
var velocityY = MathF.Max(Velocity.Y - _rules.Gravity * deltaSeconds, -_rules.MaxFallSpeed);
var altitude = Position.Y + velocityY * deltaSeconds;
```

A bounce **replaces** the vertical speed, so it feels the same after a short or a long fall. The height is
`h = v² / 2g`:

| Bounce | Speed | Height |
|---|---|---|
| Plain | 750 | 312.5 units (6.25 m) |
| Super (x1.3) | 975 | 528 |
| Booster (x1.45) | 1087.5 | 657 |
| Super on a booster (limited to x1.7) | 1275 | 903 |

A plain bounce lasts `2v / g = 1.67 s` when it lands at the same height.

## Steering and ice

On rock, steering accelerates at 2200 units/s² up to 380 units/s, and letting go brakes. After ice, only 25%
of the acceleration is left and letting go does **not** brake, until the next landing.

The column wraps: X 725 becomes 5. `ClimbWorld.ShortestOffset` measures distances through the side when that is
shorter. Forgetting it is the classic bug of wrapping worlds.

<table>
<tr>
<td align="center"><a href="../media/videos/video-20261224-193206.mp4"><img src="../media/images/ice-trail.png" alt="Ice Trail: sliding up to 120 m (31 s)"></a><br><sub>▶ Ice Trail: sliding up to 120 m (31 s)</sub></td>
</tr>
</table>

## Landing without falling through

At 900 units/s the explorer moves 15 units per step. Testing "is the foot touching the top now?" would miss.
`Climb` compares the positions **before and after** the step:

```csharp
var crossed = before >= meteor.Altitude && after < meteor.Altitude;
```

If the segment crosses the top, it is a landing. This swept test only runs while falling, which also makes the
meteors solid only from above.

## The Super Bounce window

`BounceTimer` accepts a press up to 0.12 s **before** the landing (an *input buffer*) or 0.06 s **after** it
(a *grace period*). A late press adds exactly the speed that was missing.

An early miss locks the button for 0.35 s, and pressing meanwhile restarts the wait. The first version did not
restart it, and a test showed that mashing hit 47% of the landings by chance. Now it hits less than 2%.

`ClimbScene` draws the window: a ring closes around the foot and lights up when a press counts.

<table>
<tr>
<td align="center"><img src="../media/images/countdown.png" alt="Countdown with the controls"><br><sub>Countdown with the controls</sub></td>
<td align="center"><img src="../media/images/timing-ring.png" alt="The ring lights up: press now"><br><sub>The ring lights up: press now</sub></td>
</tr>
</table>

## A field that can always be climbed

`MeteorField` builds a **main path** plus optional extras. Each step obeys two limits, using only plain bounces:

- height: at most 85% of a plain bounce (265 units);
- sideways: at most 60% of the distance the explorer can cover before coming down to that height, less after ice
  and less when meteors drift.

For a gap of 265 units, the flight lasts 1.16 s, enough for about 407 units. The farthest point of a wrapping
column is 360 away, so rock can reach any side. The same trouble never comes twice in a row on the path.
`MeteorFieldTests` checks every step of 40 seeds for each set of rules.

The screen shows 400 units below the peak, more than any gap: a fair jump never ends off-screen.
