| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Áudio

**Não há arquivos de áudio.** Efeitos e música são calculados quando o jogo inicia.

## Efeitos

`ToneGenerator.Generate` desliza uma onda de uma frequência a outra, molda o volume com um envelope (um ataque rápido evita
cliques) e converte para PCM de 16 bits.

| Som | Receita | Por quê |
|---|---|---|
| `Bounce` | Triangular, 180 a 420 Hz, 0,11 s | Uma mola esticando; suave, porque toca o tempo todo |
| `SuperBounce` | Triangular, 330 a 990 Hz, 0,2 s | Mais brilhante, e o tom sobe com a sequência |
| `Booster` | Quadrada, 160 a 760 Hz | Zumbido forte |
| `Break` | Ruído descendente | Rocha se desfazendo |
| `Ice` | Triangular, 1200 a 900 Hz | Fino e vítreo |
| `Mistimed` | Zumbido quadrado grave | Um "não" sem ser áspero |

`ClimbScene` também posiciona cada som no lado em que ele acontece.

## Música

`MenuTheme` é uma **valsa** original de 16 compassos a 92 BPM. Três tempos por compasso balançam, como quem flutua. A melodia
usa só a escala pentatônica de dó maior (dó, ré, mi, sol, lá), nada passa de sol 5, e um trecho central descansa sem bateria.
As notas são dados, e o `SongRenderer` as transforma em som, suaviza os agudos e emenda o final para o loop não ter costura.

`MusicTests` confere a escala, a nota mais alta, a duração e o volume. A música toca nos menus e durante a pausa.
