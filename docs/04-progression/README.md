| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Progression

## One idea per stage

| Stage | New idea | Cheese start | Speed | Escapes in | 3 stars | 2 stars |
|---|---|---|---|---|---|---|
| Sea of Tranquility | Rocks and boosters | 90 m | 0.6 m/s | 120 s | 20 s | 30 s |
| Crumble Belt | Fragile meteors | 120 m | 1.0 m/s | 90 s | 28 s | 40 s |
| Ice Trail | Icy meteors | 150 m | 1.2 m/s | 95 s | 38 s | 55 s |
| Drifting Orbit | Drifting meteors | 170 m | 1.4 m/s | 105 s | 47 s | 68 s |
| Deep Space | Everything at once | 190 m | 1.7 m/s | 110 s | 58 s | 85 s |

<table>
<tr>
<td align="center"><a href="../media/videos/video-20261224-193034.mp4"><img src="../media/images/sea-of-tranquility.png" alt="Sea of Tranquility: three stars (24 s)"></a><br><sub>▶ Sea of Tranquility: three stars (24 s)</sub></td>
<td align="center"><a href="../media/videos/video-20261224-193103.mp4"><img src="../media/images/crumble-belt.png" alt="Crumble Belt: boosters, cracks and a fall (14 s)"></a><br><sub>▶ Crumble Belt: boosters, cracks and a fall (14 s)</sub></td>
<td align="center"><a href="../media/videos/video-20261224-193206.mp4"><img src="../media/images/ice-trail.png" alt="Ice Trail: sliding up to 120 m (31 s)"></a><br><sub>▶ Ice Trail: sliding up to 120 m (31 s)</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/drifting-orbit.png" alt="Drifting Orbit: meteors with jets move"><br><sub>Drifting Orbit: meteors with jets move</sub></td>
<td align="center"><img src="../media/images/deep-space.png" alt="Deep Space: everything at once"><br><sub>Deep Space: everything at once</sub></td>
</tr>
</table>

The pogo stick never changes: what you learn in the first stage stays true in the last. Inside a stage, `FieldMix.Lerp`
blends an easy mix into a harder one as you rise. The endless climb does the same during its first 300 meters.

Catching the cheese earns one star and opens the next stage; speed earns the others. Stars and times only improve.

<table>
<tr>
<td align="center"><img src="../media/images/adventure.png" alt="Stages, stars and best times"><br><sub>Stages, stars and best times</sub></td>
<td align="center"><img src="../media/images/result.png" alt="Result of a climb"><br><sub>Result of a climb</sub></td>
</tr>
</table>

## Balance by simulation

An opinion about difficulty is not a measurement. `BotController` plays by the same rules as the player, and its mistakes
come from a `BotProfile`: aim, reaction and timing. Results of **400 climbs** per stage and profile (version 1.0.0):

| Stage | Weak | Medium | Strong | Medium, never presses the button |
|---|---|---|---|---|
| Sea of Tranquility | 91% | 100% | 100% | 99% |
| Crumble Belt | 44% | 98% | 100% | 95% |
| Ice Trail | 13% | 70% | 94% | 60% |
| Drifting Orbit | 2% | 79% | 100% | 69% |
| Deep Space | 0% | 44% | 93% | 24% |

Median endless climb: 115 m (weak), 336 m (medium) and 1192 m (strong).

How to read it:

- The first stage is really easy, and it does not even require the Super Bounce.
- For the medium bot, Ice Trail is a little harder than Drifting Orbit; for the weak one it is the opposite.
- Bots almost never lose by time: they always aim for the highest meteor. A cautious person, who climbs one step at a
  time, will feel the clock much more. **A bot measures difficulty, not fun**: a playtest is still needed.

`BalanceTests` protects the first and the last stage. To try new numbers, call `Simulation.Run` or `Simulation.WinRate`
from a test.

## Saves

`progress.json` keeps stars, best times and the endless record. "Reset progress", on the stage screen, asks for
confirmation and cannot be undone.

## Debug keys

In Debug builds, F9 wins and F10 loses through the normal `ClimbOver` event, so saves and unlocks also run.
