# Desenvolvimento

## Compilar

Instale o [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (Windows x64) e dê dois cliques em **`build.bat`**. O exe sai em `dist\AFTERMATCH.exe`.

O app é C# (.NET 10, WinForms + WebView2). Pastas principais:

| Pasta | O que tem |
|---|---|
| `src/ChestCounter` | O app: leitura dos replays (`ReplayAnalyzer.cs`), janela (`GuiPage.cs`, uma página HTML servida em `127.0.0.1`), relatório (`ReportWriter.cs`, `ReportStats.cs`), overlay (`NativeOverlay.cs` é a janela, `OverlayRenderer.cs` desenha; a página do OBS fica em `ReportWriter.cs`), temas (`Themes.cs`), textos (`L.T("fr", "en", "es", "pt")`). |
| `lib` | [FortniteReplayDecompressor](https://github.com/Shiqan/FortniteReplayDecompressor) com pequenas alterações ([`lib/PATCHES.md`](../lib/PATCHES.md)). |
| `content`, `assets` | Dados e imagens da caça ao tesouro, que vêm do projeto original. O `content.json` vai embutido no exe como reserva, e o app baixa a versão atual (e as imagens) do repositório do LED-N. |
| `docs` | Imagens do README e este guia. |

## Opções de linha de comando

```
AFTERMATCH.exe --lang <fr|en|es|pt>   muda o idioma
AFTERMATCH.exe --demos <pasta>        outra pasta de replays
AFTERMATCH.exe --data <pasta>         outra pasta de dados (bom para testar sem mexer no seu histórico)
AFTERMATCH.exe --once                 analisa os replays terminados e sai (escreve no terminal)
AFTERMATCH.exe --reset-config         volta as configurações ao padrão (o histórico fica)
AFTERMATCH.exe --overlay-preview <arquivo.png>   salva prévias do overlay (PNG transparente, cada estilo e estado) e sai
```

## Publicar uma versão

1. Suba a `<Version>` em `src/ChestCounter/ChestCounter.csproj`.
2. Escreva as novidades no topo de [`RELEASE_NOTES.md`](../RELEASE_NOTES.md), numa seção **Novidades da X.Y.Z**. Esse texto vira a página da release e aparece no app depois da atualização.
3. Atualize o `README.md` e o `README.en.md`, e refaça as imagens de `docs/` das telas que mudaram. Use uma cópia dos dados (`--data`) e esconda o nome da conta e os caminhos pessoais.
4. Crie a tag `vX.Y.Z` e dê push. O GitHub Actions ([`build.yml`](../.github/workflows/build.yml)) compila o exe e o anexa à release, e os apps instalados oferecem a atualização.

A release leva o `AFTERMATCH.exe` e uma cópia dele com o nome antigo, `ChestCounter.exe`. **Não tire essa cópia**: o atualizador das versões até a 2.0.2 procura um arquivo com esse nome exato, e os links de download divulgados antes da troca de nome apontam para ele. O atualizador das versões novas procura o `AFTERMATCH.exe` primeiro e o `ChestCounter.exe` como reserva, e mantém o nome do arquivo de quem atualiza.

## Dados dos usuários

Tudo fica em `%APPDATA%\ChestCounter` (`data.json`, `config.json`). O Fortnite apaga os replays antigos sozinho, então o `data.json` é a única cópia das partidas já contadas:

- não renomeie a pasta de dados nem mude o formato do `data.json` sem migrar o que já existe;
- só force uma nova análise (subir a versão do analisador) quando for preciso: as partidas cujo replay já sumiu são mantidas, mas não podem ser analisadas de novo.

## Puxar novidades do projeto original

O histórico deste fork foi reescrito, então ele não compartilha commits com o original e um `git merge` não funciona de forma limpa. Traga as novidades com `cherry-pick`, a partir do último commit do original já incluído aqui (`fc73900`, "week 5 prizes (The Final Hunt), revision 5"):

```
git remote add upstream https://github.com/LED-N/Fortnite-ChestCounter.git
git fetch upstream
git cherry-pick --no-merges fc73900..upstream/main
```

Depois de sincronizar, anote aqui o novo último commit do original para usar na próxima vez.

Textos novos do original sem tradução aparecem em inglês até receberem o 4º argumento (`L.T("fr", "en", "es", "pt")`).
