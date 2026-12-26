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

## Gerar as versões de navegador e Android

As duas compilam os mesmos arquivos do jogo de desktop; cada projeto só acrescenta um ponto de
entrada e uma classe de plataforma. Elas não estão na solution, porque precisam de ferramentas
extras e o jogo de desktop não.

### Navegador

**Usa:** o projeto `src/ToTheMoonAndBeyond.Web`, o .NET compilado para WebAssembly e uma prévia do
MonoGame, a primeira com suporte à web.

**Instale**, só uma vez (o `dotnet-serve` é um pequeno servidor web para testar):

```bash
dotnet workload restore src/ToTheMoonAndBeyond.Web/ToTheMoonAndBeyond.Web.csproj
dotnet tool install -g dotnet-serve
```

**Gere e teste:**

```bash
dotnet publish src/ToTheMoonAndBeyond.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abra `http://localhost:8080`. Abrir o `index.html` direto do disco não funciona. Para publicar,
envie o conteúdo de `artifacts/web/wwwroot` para o itch.io ou o GitHub Pages como está. Os saves
ficam no navegador do jogador.

### Android

**Usa:** o projeto `src/ToTheMoonAndBeyond.Android`, o MonoGame estável, o Android SDK e um JDK. O Visual
Studio não é necessário.

**Instale**, só uma vez. O segundo comando baixa o Android SDK e o JDK para `C:\android` e aceita
as licenças do Android; os dois últimos dizem ao build onde eles estão. No Linux e no macOS, troque
as pastas e defina as duas variáveis no seu shell.

```powershell
dotnet workload install android
dotnet build src/ToTheMoonAndBeyond.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Depois, abra um novo terminal. Se você usa o Visual Studio, a carga de trabalho "Desenvolvimento de
interface do usuário de aplicativo multiplataforma do .NET" substitui este passo.

**Gere e teste**, com um celular conectado (depuração USB ligada) ou um emulador aberto:

```bash
dotnet build src/ToTheMoonAndBeyond.Android -t:Run
```

Para ter um `.apk` e copiar para o celular, use `./scripts/publish.ps1 -Android`
([Publicar uma versão](#publicar-uma-versão)).

Para atender outro sistema, implemente `Platform/IGamePlatform.cs` em um projeto como esses.

## Publicar uma versão

`scripts/publish.ps1` gera os pacotes que os jogadores baixam. Ele roda no PowerShell 7.4+
(Windows, Linux ou macOS):

1. Mude a versão em **dois** lugares: `<Version>` no `ToTheMoonAndBeyond.csproj` e
   `GameInfo.Version` (mostrada no menu). O script para se os dois não baterem.
2. Rode `./scripts/publish.ps1` na raiz do repositório. Ele roda os testes, publica um build
   Release autocontido por sistema (o jogador não precisa do .NET) e empacota cada um em
   `artifacts/release/<versão>/`.
3. Crie a tag `v<versão>` (por exemplo `v1.1.0`) no GitHub e anexe os pacotes na release.

O padrão são todos os sistemas desktop que o MonoGame suporta: Windows, Linux e macOS, cada um
em x64 e ARM64. Escolha menos com `-Runtimes win-x64, linux-x64`. Builds Release não têm as
teclas de debug (F9/F10). Os pacotes de Windows são `.zip`; os de Linux e macOS são `.tar.gz`,
que guarda a permissão de executar o jogo. O build de macOS não é notarizado pela Apple, então
na primeira abertura o jogador precisa autorizá-lo nos ajustes de privacidade e segurança do
sistema.

O script vem da skill e encontra sozinho o projeto, o nome e a versão. `-Web` acrescenta a
versão de navegador em `.zip` e `-Android` acrescenta um `.apk`, assinado com a chave de debug
do computador que o gera: o celular só atualiza o jogo se o `.apk` novo tiver a mesma chave.
