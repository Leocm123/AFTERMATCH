<div align="center">

<img src="docs/icon.png" alt="" width="96">

# AFTERMATCH

**Your Fortnite post-match: chests, eliminations, sprites and the Infinite run, counted from your replays.**

[![version](https://img.shields.io/github/v/release/Leocm123/AFTERMATCH?style=flat-square&label=version&color=35D0FF)](https://github.com/Leocm123/AFTERMATCH/releases/latest) [![downloads](https://img.shields.io/github/downloads/Leocm123/AFTERMATCH/total?style=flat-square&label=downloads&color=8B5CFF)](https://github.com/Leocm123/AFTERMATCH/releases) ![Windows 10 and 11](https://img.shields.io/badge/Windows-10%20and%2011-3a7bd5?style=flat-square) [![MIT license](https://img.shields.io/badge/license-MIT-555?style=flat-square)](LICENSE)

### [⬇ Download AFTERMATCH](https://github.com/Leocm123/AFTERMATCH/releases/latest/download/AFTERMATCH.exe)

Windows 10 and 11 · free · no install · [release notes](https://github.com/Leocm123/AFTERMATCH/releases) · [Português](README.md)

<img src="docs/inicio.png" alt="AFTERMATCH Home tab (shown in Portuguese)" width="860">

</div>

---

## What it shows

AFTERMATCH reads the replays Fortnite saves on your PC and builds your stats by itself, match after match. Just play: a few seconds after each match, the numbers are in. Season Battle Royale and Reload matches both count, casual and ranked Reload (Reload shows separately in the per-mode stats and stays out of the Map and the Infinite tab). The window is available in English, Portuguese, French and Spanish (the screenshots are in Portuguese).

| | |
|---|---|
| **Home** | Season eliminations, the Infinite run, your last match, achievements, today's chests and eliminations, wins, goals and missions. |
| **Chests** | Total and chests per day; stats by mode, by placement, pace in the match, where you land, what your chests give, by type, by sprite and by vehicle; every match. |
| **Eliminations** | K/D, eliminations per match and per minute, records, longest elimination, goals, analysis by sprite and by squad, and every match. |
| **Infinite** | The run (wins in a row; an Infinite Anchor only keeps it when it is yours, not a teammate's), the season record, your matches as the Infinite, the Infinite Showdowns, the track of Infinites eliminated, counted as the game does (those you damaged count too, even when someone else finishes them), and the "Win as an Invader" track (one step per Infinite Level: step 10 takes 10 wins in a row, counted since the December 17 update). |
| **Sprites** | The collection book with every variant: tick what you collected, crown the mastered ones and share a picture of your progress or of just what is missing. The game's calendar shows what comes in, leaves and is still secret. |
| **Map** | Where you open chests and where you eliminate, with the season's places. |
| **Overlay** | Your numbers over the game, and a page ready for OBS. |

Also: daily and weekly chest and elimination goals (pick the numbers yourself or let the app work them out from your recent average), past seasons, 8 color themes, optional alerts in a Discord channel (victory, many eliminations or chests, the Infinite run, goals reached, records and the session summary: you pick which, and can attach the match's replay) and a performance mode for lower-end PCs.

## Getting started

> [!IMPORTANT]
> **Turn on replays in Fortnite**: *Settings → Game → Replays → Record Replays: **On***. Without replays, AFTERMATCH has nothing to read.

1. **[Download AFTERMATCH](https://github.com/Leocm123/AFTERMATCH/releases/latest/download/AFTERMATCH.exe)**. The file is `AFTERMATCH.exe`, and that is all: nothing to install.
2. **Run `AFTERMATCH.exe`.** Windows may show *"Windows protected your PC"* because the program has no paid digital signature. Click **More info → Run anyway**.
3. **Done.** The app opens in your Windows language, and the replays already on your PC are counted right away. Language, theme and goals are in **Settings**.
4. **Keep AFTERMATCH open while you play.** You can minimize it: it keeps counting.

> [!TIP]
> Fortnite deletes its oldest replays by itself, and a match played with the app closed is not counted. Turn on **Settings → Open with Fortnite** so you never have to think about it. What the app already counted is kept, even after the replay is gone.

## Is it safe?

- ✅ **Only reads the replay files** Fortnite itself writes to `%LOCALAPPDATA%\FortniteGame\Saved\Demos`, without changing them.
- ✅ **Does not touch the game**: no Fortnite file is modified, nothing is injected, the game's memory is never read.
- ✅ **No login, no Epic account.** None of your data is sent. The app only goes online to check for updates (here on GitHub), to download the season's map and places ([fortnite-api.com](https://fortnite-api.com)) and the treasure hunt data (from the original project). Discord alerts are only sent if you paste a webhook in the settings, and the replay file only goes with them if you choose so.
- ✅ **Open source**: every version is built by GitHub Actions from the code in this repository.
- ✅ **Lightweight**: runs at low priority and idles between matches.

The overlay only shows your own numbers (chests, eliminations, goals). If you use it in a tournament, check the organizers' rules about overlays.

## Overlay

Set Fortnite to **Windowed Fullscreen** (*Settings → Video → Window Mode*) for the overlay to show over the game. The **Overlay** tab sets what it counts (chests, eliminations or both), its style, size and opacity. The styles are **HUD** (shadowed figures, like a scoreboard), **Panel** (a dark card with the goals as bars) and **Clean** (outlined figures, on one line or stacked). During a match only a red dot shows: its chests come in once it is over and the replay is read.

| Shortcut | What it does |
|---|---|
| **Ctrl+Shift+O** | Show / hide the overlay (works in game). |
| **Ctrl+Shift+L** | Lock / unlock. Unlocked, drag it to move it. |

**Streaming (OBS):** the app keeps `%APPDATA%\ChestCounter\overlay.html` up to date, with a transparent background. In OBS: *Sources → + → Browser*, tick *Local file* and pick that file (width 460, height 300). **Copy the path** in the Overlay tab copies it for you. To show it on stream only, turn off the in-game overlay: the page keeps being updated.

## Your data

Everything stays on your PC, in `%APPDATA%\ChestCounter` (**Help → Open the data folder**):

| File | What it is |
|---|---|
| `data.json` | Your whole history. **Back it up** if you change PC. |
| `config.json` | Your settings and the overlay position. |
| `report.html` | The chests report, to open in a browser. |
| `overlay.html` | The transparent overlay for OBS. |
| `matches.csv` | One line per match, for Excel or Google Sheets. |
| `errors.log` | Details of replays that could not be read. |

Updates keep your history and settings.

## Updates

At startup, AFTERMATCH checks GitHub for a new version. If there is one, the **Home** tab shows what's new and an **Install** button: it downloads, checks and restarts by itself. **Settings → Updates**: *Offered* (default), *Installed automatically* or *Off*.

## FAQ

**Nothing is counted.** Check that replays are on in Fortnite and that the app was open when the match ended. The **Activity** on the Home tab says why a match was skipped.

**My antivirus flagged the file.** Programs without a paid digital signature sometimes get false alerts. All the code is here, and each version's exe is built from it by GitHub Actions.

**The window is blank or opened in my browser.** The window uses Microsoft Edge WebView2, built into Windows 11 and almost every Windows 10. Without it, the app opens the same page in your browser. You can install it from [Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/) (*Evergreen Bootstrapper*).

**I have `ChestCounter.exe`: is it another program?** No: it is the same app, under its name until version 2.0.2, and it keeps updating itself. For the new name, close the app (**Quit the counter**), download `AFTERMATCH.exe`, run it and delete `ChestCounter.exe`: your history is in the data folder and stays there.

**Can a match count twice?** No, even if you rename or save the replay.

**I played with the app closed.** Open AFTERMATCH before Fortnite deletes the replay: the matches still on your PC are counted right away.

**How do I uninstall it?** **Help → Uninstall AFTERMATCH**: it closes, turns off *Open with Fortnite* and deletes the exe. You choose whether to keep your history or delete everything.

## Found a problem?

[Open an issue](https://github.com/Leocm123/AFTERMATCH/issues/new/choose) saying what happened, with `errors.log` attached (**Help → Open the error log**). The **Report a problem** button on the Help tab takes you there.

## Credits and license

AFTERMATCH started as a customized version of [Fortnite Chest Counter](https://github.com/LED-N/Fortnite-ChestCounter) by LED-N, and keeps its [MIT](LICENSE) license.

- Replay reading: [FortniteReplayDecompressor](https://github.com/Shiqan/FortniteReplayDecompressor) by Shiqan (MIT), slightly modified ([`lib/PATCHES.md`](lib/PATCHES.md)).
- Season map and places: [fortnite-api.com](https://fortnite-api.com). Sprite names, variants and abilities: Fortnite Wiki and [fortniteking.com](https://fortniteking.com). Winterfest sprite pictures: [Sprite Checklist](https://spritechecklist.org); Frozen variants and the Override sprites: [Sprite Trading](https://spritetrading.com).
- [Anton](https://fonts.google.com/specimen/Anton) and [Pirata One](https://fonts.google.com/specimen/Pirata+One) fonts (SIL Open Font License).
- Window: [Microsoft Edge WebView2](https://developer.microsoft.com/microsoft-edge/webview2/).

Want to build it or contribute? See [`docs/DESENVOLVIMENTO.md`](docs/DESENVOLVIMENTO.md) (in Portuguese).

AFTERMATCH is not affiliated with, endorsed or sponsored by Epic Games. Fortnite and the game's pictures are trademarks and property of Epic Games, Inc.
