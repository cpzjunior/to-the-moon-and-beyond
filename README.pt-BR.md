| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# To the Moon and Beyond: One Leap For My Cheese

Jogo casual de plataforma vertical feito com MonoGame (C#/.NET). Um explorador atrapalhado, em um
pula-pula, salta de meteorito em meteorito, em baixa gravidade, atrás de um queijo que flutua cada
vez mais alto.

Este é um **jogo didático**, feito com a skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame):
o código é todo documentado, e os [capítulos](#aprenda-com-o-código) explicam o porquê das decisões.

## Recursos

- **Física de pula-pula em baixa gravidade:** você quica sozinho; seu papel é mover e escolher onde pousar.
- **Super Bounce:** aperte o botão logo antes de pousar (ou um instante depois) para subir muito mais.
- **Quatro tipos de meteorito:** rocha, impulso, frágil (quebra após o contato) e gelado (você mantém o
  embalo e controla mal). Alguns se movem para os lados.
- **Aventura:** cinco fases, cada uma com uma ideia nova, e até três estrelas por velocidade.
  Alcance o queijo antes que ele se perca para sempre no espaço.
- **Subida infinita:** sem queijo, com dificuldade crescente; a pontuação é a sua altura máxima.
- **Opções:** 5 idiomas (English, Português, Español, Italiano, Deutsch), três volumes, teclado, mouse ou
  controle, tela cheia, 4 temas de cores do menu, anel de tempo e efeitos de movimento.
- **Sem arquivos de arte ou som:** tudo é desenhado com formas e sintetizado em código.

## Capturas de tela

<table>
<tr>
<td align="center"><img src="docs/media/images/menu.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><img src="docs/media/images/adventure.png" alt="Fases, estrelas e melhores tempos"><br><sub>Fases, estrelas e melhores tempos</sub></td>
<td align="center"><img src="docs/media/images/timing-ring.png" alt="O anel acendeu: aperte agora"><br><sub>O anel acendeu: aperte agora</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/drifting-orbit.png" alt="Órbita à Deriva: meteoritos com jatos se movem"><br><sub>Órbita à Deriva: meteoritos com jatos se movem</sub></td>
<td align="center"><img src="docs/media/images/deep-space.png" alt="Espaço Profundo: tudo ao mesmo tempo"><br><sub>Espaço Profundo: tudo ao mesmo tempo</sub></td>
<td align="center"><img src="docs/media/images/result.png" alt="Resultado de uma subida"><br><sub>Resultado de uma subida</sub></td>
</tr>
</table>

## Vídeos

Clique em uma imagem para abrir o vídeo. Os vídeos são mudos.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261224-193034.mp4"><img src="docs/media/images/sea-of-tranquility.png" alt="Mar da Tranquilidade: três estrelas (24 s)"></a><br><sub>▶ Mar da Tranquilidade: três estrelas (24 s)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-193103.mp4"><img src="docs/media/images/crumble-belt.png" alt="Cinturão Quebradiço: impulsos, rachaduras e uma queda (14 s)"></a><br><sub>▶ Cinturão Quebradiço: impulsos, rachaduras e uma queda (14 s)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-193206.mp4"><img src="docs/media/images/ice-trail.png" alt="Trilha de Gelo: deslizando até 120 m (31 s)"></a><br><sub>▶ Trilha de Gelo: deslizando até 120 m (31 s)</sub></td>
</tr>
</table>

## Requisitos

O jogo de desktop só precisa do [.NET 10 SDK](https://dotnet.microsoft.com/download). As outras
versões são opcionais:

| Versão | Projeto | MonoGame | O que instalar além do .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/ToTheMoonAndBeyond` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/ToTheMoonAndBeyond.Web` | WebGL2 3.8.7-preview.1 (uma prévia) | Workload `wasm-tools` |
| Android 9 ou mais novo | `src/ToTheMoonAndBeyond.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e um JDK |

Os comandos estão em [Gerar as versões de navegador e Android](docs/03-how-to/README.pt-BR.md#gerar-as-versões-de-navegador-e-android).

## Executar

```bash
dotnet tool restore
dotnet run --project src/ToTheMoonAndBeyond
dotnet test
```

## Como jogar

| | Teclado | Mouse | Controle | Toque |
|---|---|---|---|---|
| Mover | A/D ou setas | Mover o ponteiro | Analógico esquerdo ou direcional | Polegar esquerdo, em qualquer ponto da metade esquerda |
| Super Bounce | Espaço, W ou Cima | Clique esquerdo | A | Toque na metade direita |
| Menus | Setas, Enter, Esc | Passar, clicar, roda | Direcional, A, B | Botões na tela, ou dois toques na linha |
| Pausa | Esc ou P | — | Start | Botão no painel da direita |
| Tela cheia | F11 ou Alt+Enter | — | — | — |
| Captura de tela | F2 | — | — | — |
| Gravar vídeo (requer ffmpeg) | F3 | — | — | — |

O padrão é o teclado; mude em **Opções**. Um anel se fecha em volta do pula-pula quando o pouso está
próximo: aperte quando ele acender. Apertar cedo demais bloqueia o botão por 0,35 s, e apertar de novo
nesse tempo reinicia a espera. Saia por um lado da coluna para entrar pelo outro. Cair abaixo da tela
encerra a subida.

Em builds Debug, **F9** vence e **F10** perde a subida atual.

## Aprenda com o código

| Capítulo | O que você vai aprender |
|---|---|
| [1. Arquitetura](docs/01-architecture/README.pt-BR.md) | Camadas, um Core puro, eventos, controladores, dados no lugar de `if` |
| [2. Física do pula-pula](docs/02-pogo-physics/README.pt-BR.md) | A vida de um quadro, saltos, pouso por varredura, janela de tempo, um campo sempre escalável |
| [3. Receitas](docs/03-how-to/README.pt-BR.md) | Adicionar texto, meteorito, fase e som; capturar telas e vídeos; publicar |
| [4. Progressão](docs/04-progression/README.pt-BR.md) | Fases, estrelas, saves e balanceamento por simulação |
| [5. Áudio](docs/05-audio/README.pt-BR.md) | Sons e música sem arquivos |

O build exige: avisos são erros, sem usings implícitos, tipos de referência anuláveis e documentação
XML em todo membro público.

## Contribuição e licença

Veja [CONTRIBUTING](CONTRIBUTING.pt-BR.md). O código está sob a [Licença MIT](LICENSE).

## Créditos

Conceito original: [To the Moon and Beyond: One Leap For My Cheese](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/to-the-moon-and-beyond-one-leap-for-my-cheese), do repositório
[project-ideas](https://github.com/cpzjunior/project-ideas). O conceito é inspirado em Doodle Jump.

Fontes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro (Mark Simonson),
sob a SIL Open Font License (veja `src/ToTheMoonAndBeyond/Content/Fonts`).
Música e efeitos sonoros: originais, gerados pelo código do jogo.
