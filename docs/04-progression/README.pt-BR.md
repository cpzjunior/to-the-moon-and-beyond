| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Progressão

## Uma ideia por fase

| Fase | Ideia nova | Início do queijo | Velocidade | Escapa em | 3 estrelas | 2 estrelas |
|---|---|---|---|---|---|---|
| Mar da Tranquilidade | Rochas e impulsos | 90 m | 0,6 m/s | 120 s | 20 s | 30 s |
| Cinturão Quebradiço | Meteoritos frágeis | 120 m | 1,0 m/s | 90 s | 28 s | 40 s |
| Trilha de Gelo | Meteoritos gelados | 150 m | 1,2 m/s | 95 s | 38 s | 55 s |
| Órbita à Deriva | Meteoritos móveis | 170 m | 1,4 m/s | 105 s | 47 s | 68 s |
| Espaço Profundo | Tudo ao mesmo tempo | 190 m | 1,7 m/s | 110 s | 58 s | 85 s |

O pula-pula nunca muda: o que você aprende na primeira fase vale na última. Dentro de uma fase, `FieldMix.Lerp` mistura
uma composição fácil com outra mais difícil conforme você sobe. A subida infinita faz o mesmo nos primeiros 300 metros.

Alcançar o queijo dá uma estrela e abre a próxima fase; a velocidade dá as outras. Estrelas e tempos só melhoram.

## Balanceamento por simulação

Opinião sobre dificuldade não é medição. O `BotController` joga com as mesmas regras do jogador, e seus erros vêm de um
`BotProfile`: mira, reação e tempo. Resultados de **400 subidas** por fase e perfil (versão 1.0.0):

| Fase | Fraco | Médio | Forte | Médio, sem nunca apertar o botão |
|---|---|---|---|---|
| Mar da Tranquilidade | 91% | 100% | 100% | 99% |
| Cinturão Quebradiço | 44% | 98% | 100% | 95% |
| Trilha de Gelo | 13% | 70% | 94% | 60% |
| Órbita à Deriva | 2% | 79% | 100% | 69% |
| Espaço Profundo | 0% | 44% | 93% | 24% |

Mediana da subida infinita: 115 m (fraco), 336 m (médio) e 1192 m (forte).

Como ler:

- A primeira fase é realmente fácil e nem exige o Super Bounce.
- Para o robô médio, a Trilha de Gelo é um pouco mais difícil que a Órbita à Deriva; para o fraco é o contrário.
- Os robôs quase nunca perdem por tempo: sempre miram no meteorito mais alto. Uma pessoa cautelosa, que sobe um degrau
  por vez, sentirá muito mais o relógio. **Um robô mede dificuldade, não diversão**: ainda é preciso jogar.

`BalanceTests` protege a primeira e a última fase. Para testar números novos, chame `Simulation.Run` ou
`Simulation.WinRate` em um teste.

## Saves

`progress.json` guarda estrelas, melhores tempos e o recorde infinito. "Apagar progresso", na tela de fases, pede
confirmação e não pode ser desfeito.

## Teclas de Debug

Em builds Debug, F9 vence e F10 perde pelo evento normal `ClimbOver`, então saves e desbloqueios também rodam.
