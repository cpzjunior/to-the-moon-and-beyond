| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. Receitas

## Adicionar um texto

Adicione a chave aos cinco arquivos de `Content/Lang/` e use `Text.Get("chave")`, ou `Text.Format` com `{0}`. Os testes
conferem se chaves e marcadores coincidem e se todo caractere existe nas fontes (Latin-1).

## Adicionar um tipo de meteorito

1. Adicione o valor em `MeteorKind`.
2. Dê a ele uma chance em `FieldMix` (e em `Lerp`) e sorteie-o em `MeteorField.PickKind`.
3. Defina o efeito em `PogoRules.SpeedOf` ou em `Climb.BounceOn`.
4. Desenhe-o em `WorldArt.DrawMeteor`, com **forma** própria, não só uma cor.
5. Escolha o som em `ClimbScene.OnBounced` e adicione um caso em `Each_kind_bounces_with_its_own_speed`.

## Adicionar uma fase

1. Adicione o valor em `StageId` e uma entrada em `StageCatalog`, na mesma ordem.
2. Adicione as cores em `SkyPalette` e as chaves `stage.<Id>` e `stage.<Id>.description`.
3. Simule ([capítulo 4](../04-progression/README.pt-BR.md#balanceamento-por-simulação)).

## Adicionar uma opção

Adicione uma propriedade em `GameSettings` (com sanitização), um método em `GameServices` que a aplica e salva, e uma
linha em `OptionsScene`.

<table>
<tr>
<td align="center"><img src="../media/images/options.png" alt="Opções"><br><sub>Opções</sub></td>
</tr>
</table>

## Adicionar um som

Adicione um valor em `SoundCue`, uma receita em `AudioService` e toque-o em um tratador de evento
([capítulo 5](../05-audio/README.pt-BR.md)).

## Capturar telas e vídeos

- **F2** salva um PNG de 1280x720 em `Imagens/To the Moon and Beyond/`.
- **F3** inicia e para um MP4 em `Vídeos/To the Moon and Beyond/`. Requer `ffmpeg` no `PATH`; no Windows,
  `winget install Gyan.FFmpeg` e depois reabra o terminal ou a IDE.

Os vídeos são mudos, porque o MonoGame não expõe o áudio mixado. Para ter som, use o OBS Studio. Pare com F3 ou feche a
janela: o botão Stop do depurador pode deixar um arquivo quebrado.

Uma tela capturada com F2 e um vídeo gravado com F3 (clique para abrir):

<table>
<tr>
<td align="center"><img src="../media/images/menu.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><a href="../media/videos/video-20261224-193034.mp4"><img src="../media/images/sea-of-tranquility.png" alt="Mar da Tranquilidade: três estrelas (24 s)"></a><br><sub>▶ Mar da Tranquilidade: três estrelas (24 s)</sub></td>
</tr>
</table>

Os arquivos usados nestes documentos ficam em `docs/media/`.

## Publicar uma versão

1. Use a mesma versão em `<Version>` (csproj) e em `GameInfo.Version`.
2. Execute `./scripts/publish.ps1` no PowerShell 7.

O script roda os testes e cria um zip autossuficiente por sistema em `artifacts/release/<versão>/`.
