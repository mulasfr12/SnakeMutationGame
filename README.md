# Snake Mutation Game

A 2D grid-based Snake game built with MonoGame where the arena mutates every 20 seconds, forcing you to constantly adapt your strategy.

## Gameplay

Control a snake on a 25×18 grid. Eat food to grow and score points. Survive as long as possible — but every 20 seconds the map layout changes, obstacles shift, and the snake moves faster.

- **Regular food** — +10 points, spawns immediately after eating
- **Golden food** — +50 points, 20% chance to appear after eating regular food, expires after 8 seconds
- The snake speeds up with each mutation (150ms → 80ms minimum tick)
- A 3-second warning window previews incoming wall positions before the map switches

## Controls

| Key | Action |
|---|---|
| Arrow Keys / WASD | Move |
| P / ESC | Pause / Resume |
| T | Cycle color theme |
| M | Toggle mute |
| Enter | Start / Restart |
| ESC (Game Over) | Quit |

## Maps

Six preset layouts rotate each mutation cycle. The game guarantees no wall ever spawns on the snake body or food.

| Map | Description |
|---|---|
| Open Arena | No obstacles |
| Center Box | Hollow rectangle in the centre |
| Side Pillars | Two vertical walls with a gap through the middle |
| Cross Map | Plus sign with open centre passage |
| Corridors | Horizontal dividers with centre gaps |
| Four Corners | Solid blocks in each corner |

## Themes

Four visual themes selectable at any time with **T**.

| Theme | Look |
|---|---|
| Classic | Dark background, green snake |
| Ocean | Deep blue background, cyan snake |
| Neon | Black background, vivid accent colours |
| Desert | Warm earth tones, orange snake |

## High Score

The all-time high score is saved automatically to `%APPDATA%\SnakeMutationGame\highscore.dat` and persists between sessions.

## Stack

- .NET 8
- MonoGame 3.8 (DesktopGL)

## Project Structure

```
SnakeMutationGame/
├── Content/
│   └── DefaultFont.spritefont
├── Core/
│   ├── AudioManager.cs     — procedural PCM sound effects
│   ├── Food.cs             — regular food spawning
│   ├── InputManager.cs     — keyboard input with direction buffering
│   ├── MapLayout.cs        — single obstacle layout definition
│   ├── MapManager.cs       — preset maps, mutation switching, fairness checks
│   ├── Renderer.cs         — all drawing logic
│   ├── ScoreManager.cs     — score, survival time, persistent high score
│   ├── Snake.cs            — movement, growth, collision
│   ├── SpecialFood.cs      — golden food with expiry timer
│   └── ThemeManager.cs     — four colour themes
├── Enums/
│   └── Direction.cs
├── Models/
│   ├── ColorTheme.cs
│   ├── GameState.cs
│   └── Position.cs
├── GameConfig.cs           — all constants (grid, timing, scoring)
├── Game1.cs                — game loop and state machine
└── Program.cs
```
