| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Arquitetura

O jogo é um projeto dividido em pastas. Uma regra sustenta tudo: **`Core/` não conhece o MonoGame**.

| Pasta | Função | Equivalente em um sistema de negócios |
|---|---|---|
| `Core/` | Regras, física, campo, robô, progressão | Domínio |
| `Scenes/` | Telas e o fluxo entre elas | Controllers ou páginas |
| `Rendering/`, `UI/`, `Audio/` | O que se vê e ouve | Views |
| `Input/`, `Settings/`, `Localization/` | Dispositivos, arquivos, textos | Infraestrutura |
| `MoonGame.cs` | Cria e conecta tudo | Composition root |

As dependências apontam só para dentro do Core. Por isso os testes jogam centenas de subidas em
segundos, sem janela.

## Eventos

`Climb` nunca toca um som. Ele publica o que aconteceu, e quem se importa reage:

```csharp
_events.Publish(new SuperBounced(Explorer.Position, _chain));
```

`ClimbScene` assina os eventos em `Enter` e descarta as assinaturas em `Exit`. Esquecer a segunda parte
manteria viva uma cena morta e tocaria cada som duas vezes.

## Controladores

Teclado, mouse, controle e o robô dos testes implementam `IExplorerController` e devolvem um
`ExplorerCommand` (direção e botão). Eles recebem um `IClimbView` somente leitura e nunca movem o
explorador: o `Core` aplica os mesmos limites a todos. Este é o padrão **Strategy**.

## Regras são dados

`ClimbRules`, `FieldMix`, `PogoRules` e `CheeseRules` são records. A subida infinita não é um segundo jogo: é um
`ClimbRules` com `Cheese` nulo. Uma fase nova é uma entrada nova no `StageCatalog`.

## Tempo no lugar de estado

A altitude do queijo e a posição dos meteoritos móveis são **funções puras do tempo**. Nada precisa ser
atualizado, as repetições coincidem e o robô pode perguntar onde um meteorito *vai* estar.

## Cenas, tela e saves

- O `SceneManager` troca de cena no início da próxima atualização, nunca no meio da atual.
- Tudo é desenhado em uma tela virtual de 1280x720 e escalado com barras pretas.
- `settings.json` e `progress.json` ficam nos dados de aplicativo do usuário (no Windows,
  `%APPDATA%\ToTheMoonAndBeyond`). Eles são corrigidos ao carregar: um arquivo quebrado nunca impede o jogo.
  Se essa pasta não puder ser usada, `SaveFolder` tenta a pasta do usuário e depois uma temporária, com um aviso.
