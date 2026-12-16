# Mini Platformer

A 2D platformer built with Godot 4 and C#. This project is a study in tight movement, atmosphere, and exploration, inspired by games such as Hollow Knight.

The current goal is a small but complete MVP: move, jump, collect coins, lose and regain lives, and finish the level.

## Status

Implemented so far:

- Horizontal movement with a two-frame walk animation and sprite flipping.
- Jump with ground detection (no double jump).
- Tile-based level with ground, floating platforms, pits, and hazards.
- Collectible coins worth 10 points each.
- Lives system: 3 lives, losing one on hazard or fall, respawning at the spawn point with 1 second of invulnerability.
- HUD showing score and lives.
- Score tracking stored in the global GameManager.
- Game over message and restart with the R key.
- Main menu with Play and Quit.

Still to come:

- Victory condition (collect all coins).
- Polish and audio.

## Controls

- Move left: A or Left Arrow.
- Move right: D or Right Arrow.
- Jump: Space, W, or Up Arrow.

## Tech stack

- Engine: Godot 4.7 .NET (C#).
- Physics: CharacterBody2D.
- Art: Kenney Pixel Platformer 1.2 (CC0). See `Assets/CREDITS.md`.

## Requirements

- Godot 4.7 .NET edition.
- .NET SDK (the project targets `net8.0`; a newer SDK such as .NET 10 also works).

## Running the project

Open the project in the editor:

```bash
cd mini-platformer
godot --editor --path .
```

Run the game directly:

```bash
godot --path .
```

Build the C# solution from the terminal:

```bash
dotnet build MiniPlatformer.sln
```

## Project structure

```text
mini-platformer/
├── Assets/
│   ├── Characters/       Player sprites
│   ├── Environment/      Tiles, coins, hazards, and background
│   ├── Audio/            Reserved for future audio assets
│   ├── CREDITS.md        Asset credits and licenses
│   └── Licenses/
├── Scenes/
│   ├── Coin.tscn
│   ├── Hazard.tscn
│   ├── HUD.tscn
│   ├── Level1.tscn
│   ├── MainMenu.tscn
│   ├── Player.tscn
│   └── Tileset.tres
├── Scripts/
│   ├── Coin.cs
│   ├── GameManager.cs
│   ├── Hud.cs
│   ├── LevelManager.cs
│   ├── MainMenu.cs
│   └── Player.cs
├── MiniPlatformer.csproj
├── MiniPlatformer.sln
├── project.godot
└── README.md
```

## Credits

Pixel art comes from the Kenney Pixel Platformer pack, licensed under CC0. See `Assets/CREDITS.md` for details.
