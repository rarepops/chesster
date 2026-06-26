# chesster

A 3D **draughts** (checkers) game built in Unity — the name is a chess/checkers
portmanteau, but the game is draughts.

Two teams play in turns on a procedurally generated board. The rules are the real
ones: pieces move diagonally, captures are jumps over an adjacent enemy, **captures
are forced** (if any capture is available you must play one), reaching the far side
**promotes** a piece to a king, and a team wins when its opponent has no pieces left.
The board size and number of starting rows are configurable from the menu.

## How it works

The game code lives in `Assets/Scripts/`:

- **BoardGenerator** — procedurally builds the N×N board of light/dark squares and
  places each team's pieces; board size (`squaresNumber`) and starting rows
  (`draughtRows`) are adjustable.
- **Draught** — a piece: computes its valid moves/captures, handles promotion to
  king, and the selection glow.
- **Square** / **SquareClick** — board tiles and click handling.
- **GameMaster** — turn flow and rules: forced-capture selection, turn switching,
  victory check, the match timer, and sound playback (singleton).
- **WinHandler** — shows the victory banner.
- **GUI/** — menu and options: `DraughtsSwitcher` (carries the board settings into
  the game scene), `MenuSwitcher`, `SwitchCanvas`, `SliderToInputField`,
  `ExitApplication`.
- **Utility/** — `CameraSlider`, `LookAt`, `Rotate` camera/visual helpers.

Two scenes: **Menu** (set up a match) and **Draughts** (play it).

## Project layout

```
Assets/
  Scenes/Menu.unity, Draughts.unity
  Scripts/                 game code (Enum/, GUI/, Utility/ subfolders)
  Prefabs/                 squares and piece prefabs
  Resources/               board/piece models, textures, audio
  Skybox/                  Cope! Free Skybox Pack (bundled)
  Standard Assets/         Unity Standard Assets (bundled)
ProjectSettings/           Unity project configuration
```

The `Skybox` (Cope! Free Skybox Pack) and `Standard Assets` folders are third-party
packages kept as originally imported, under their own licenses.

## Running it

Open the folder as a project in the Unity Hub. It was created with **Unity
5.5.0b5**; a current editor will offer to upgrade it on first open. Open
`Assets/Scenes/Menu.unity`, press Play, pick a board size, and start a match.

## License

Copyright © 2016–2026 Rares-Sebastian Popa.

Licensed under the **PolyForm Strict License 1.0.0** — see [LICENSE.md](LICENSE.md).
This permits noncommercial use only, with no distribution of the software or of
changes or new works based on it.
