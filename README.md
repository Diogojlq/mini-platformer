# Mini Platformer

A 2D platformer built with Godot 4 and C#. This project is a study in tight movement, atmosphere, and exploration, inspired by games such as Hollow Knight.

The current goal is a small but complete MVP: move, jump, collect batteries, lose and regain lives, and finish the level.

## Status

Implemented so far:

- Horizontal movement with animated run and sprite flipping.
- Jump with ground detection, coyote time, and jump buffer (no double jump).
- Tile-based level with ground, floating platforms, pits, and hazards.
- Collectible batteries worth 10 points each, with a collect animation.
- Lives system: 3 lives, losing one on hazard or fall, respawning at the spawn point with 1 second of invulnerability.
- HUD showing score and lives.
- Score tracking stored in the global GameManager.
- Game over message and restart with the R key.
- Victory condition: collect all batteries to finish the level.
- Main menu with Play and Quit.
- Basic sound effects (jump, collect, hurt, game over, victory).

Still to come:

- More levels.
- Background music.
- Moving enemies and additional mechanics.

## Controls

- Move left: A or Left Arrow.
- Move right: D or Right Arrow.
- Jump: Space, W, or Up Arrow.
- Restart (on game over or victory): R.

## Tech stack

- Engine: Godot 4.7 .NET (C#).
- Physics: CharacterBody2D.
- Art: Super Grotto Escape by ansimuz (public domain / CC0). See `Assets/CREDITS.md`.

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
│   ├── Audio/            Sound effects (jump, collect, hurt, game over, victory)
│   ├── Characters/       Player sprites (idle, run, jump, hurt)
│   ├── Environment/      Tileset, parallax layers, bat, and battery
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
│   ├── AudioManager.cs
│   ├── Coin.cs
│   ├── GameManager.cs
│   ├── Hazard.cs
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

Art comes from the Super Grotto Escape pack by ansimuz (public domain / CC0). Sound effects are generated in-project. See `Assets/CREDITS.md` for details.
