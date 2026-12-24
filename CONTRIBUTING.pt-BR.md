| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Como contribuir

Correções, ideias de jogo, ajustes de balanceamento, traduções e código ou documentação mais claros são
bem-vindos. O código existe para ser lido tanto quanto jogado.

## Issues

Para um bug, informe a versão (menu principal), o sistema operacional, os controles, a fase, os passos, o
que aconteceu e o que você esperava. Para uma ideia, explique como ela muda o jeito de jogar.

## Pull requests

Mantenha o foco. Abra uma issue antes para novos modos, novas fases ou mudanças de arquitetura. Antes de abrir:

- execute `dotnet build` e `dotnet test`: avisos são erros;
- jogue a mudança ao menos uma vez: testes não mostram se algo é divertido.

## Código

- Mantenha `Core/` sem MonoGame e comunique por eventos.
- Documente todo membro público e escreva todos os `using`.
- Escreva comentários em inglês que expliquem o porquê.
- Cubra mudanças em `Core/` com testes e justifique o balanceamento com [simulações](docs/04-progression/README.pt-BR.md#balanceamento-por-simulação).

## Textos e recursos

- Um texto novo precisa da chave nos cinco arquivos de `src/ToTheMoonAndBeyond/Content/Lang/`, em Latin-1.
- Atualize todas as versões de um documento: `.md`, `.pt-BR.md` e `.ai.md`. Se não puder traduzir, avise.
- A arte continua feita de formas e o áudio, sintetizado. Fontes novas precisam de licença que permita redistribuição.

## Licença

As contribuições são distribuídas sob a [Licença MIT](LICENSE).
