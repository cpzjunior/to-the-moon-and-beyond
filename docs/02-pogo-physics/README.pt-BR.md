| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. Física do pula-pula

## A vida de um quadro

1. `MoonGame` roda um **passo fixo** de 1/60 s.
2. O controlador devolve um `ExplorerCommand`.
3. `Climb.Update` julga o botão, move o explorador, procura um pouso, atualiza o pico e verifica os finais.
4. Os eventos viram sons e partículas; depois a cena é desenhada.

## O salto

`Explorer.Step` usa **Euler semi-implícito**: primeiro a velocidade, depois a posição com a velocidade nova.

```csharp
var velocityY = MathF.Max(Velocity.Y - _rules.Gravity * deltaSeconds, -_rules.MaxFallSpeed);
var altitude = Position.Y + velocityY * deltaSeconds;
```

Um quique **substitui** a velocidade vertical, então a sensação é a mesma após uma queda curta ou longa. A
altura é `h = v² / 2g`:

| Quique | Velocidade | Altura |
|---|---|---|
| Normal | 750 | 312,5 unidades (6,25 m) |
| Super (x1,3) | 975 | 528 |
| Impulso (x1,45) | 1087,5 | 657 |
| Super no impulso (limitado a x1,7) | 1275 | 903 |

Um quique normal dura `2v / g = 1,67 s` quando pousa na mesma altura.

## Movimento lateral e gelo

Na rocha, mover acelera a 2200 unidades/s² até 380 unidades/s, e soltar freia. Depois do gelo, restam só 25% da
aceleração e soltar **não** freia, até o próximo pouso.

A coluna dá a volta: X 725 vira 5. `ClimbWorld.ShortestOffset` mede distâncias pela lateral quando é mais curto.
Esquecer isso é o erro clássico de mundos que dão a volta.

<table>
<tr>
<td align="center"><a href="../media/videos/video-20261224-193206.mp4"><img src="../media/images/ice-trail.png" alt="Trilha de Gelo: deslizando até 120 m (31 s)"></a><br><sub>▶ Trilha de Gelo: deslizando até 120 m (31 s)</sub></td>
</tr>
</table>

## Pousar sem atravessar

A 900 unidades/s, o explorador anda 15 unidades por passo. Testar "o pé está tocando o topo agora?" falharia.
`Climb` compara as posições **antes e depois** do passo:

```csharp
var crossed = before >= meteor.Altitude && after < meteor.Altitude;
```

Se o segmento cruza o topo, houve pouso. Esse teste por varredura só roda na queda, o que também torna os
meteoritos sólidos apenas por cima.

## A janela do Super Bounce

`BounceTimer` aceita um aperto até 0,12 s **antes** do pouso (*input buffer*) ou 0,06 s **depois** (*período de
tolerância*). Um aperto tardio soma exatamente a velocidade que faltava.

Um erro por antecipação bloqueia o botão por 0,35 s, e apertar nesse tempo reinicia a espera. A primeira versão não
reiniciava, e um teste mostrou que apertar sem parar acertava 47% dos pousos por acaso. Agora acerta menos de 2%.

`ClimbScene` desenha a janela: um anel se fecha em volta do pé e acende quando o aperto vale.

<table>
<tr>
<td align="center"><img src="../media/images/countdown.png" alt="Contagem regressiva com os controles"><br><sub>Contagem regressiva com os controles</sub></td>
<td align="center"><img src="../media/images/timing-ring.png" alt="O anel acendeu: aperte agora"><br><sub>O anel acendeu: aperte agora</sub></td>
</tr>
</table>

## Um campo sempre escalável

`MeteorField` monta um **caminho principal** e extras opcionais. Cada degrau obedece a dois limites, contando só
com quiques normais:

- altura: no máximo 85% de um quique normal (265 unidades);
- lateral: no máximo 60% da distância que o explorador percorre antes de descer até aquela altura, menos após
  gelo e menos quando há meteoritos móveis.

Para um vão de 265 unidades, o voo dura 1,16 s, o bastante para cerca de 407 unidades. O ponto mais distante de uma
coluna que dá a volta está a 360, então da rocha se alcança qualquer lado. O mesmo problema nunca vem duas vezes
seguidas no caminho. `MeteorFieldTests` confere cada degrau de 40 sementes para cada conjunto de regras.

A tela mostra 400 unidades abaixo do pico, mais que qualquer vão: um salto justo nunca termina fora da tela.
