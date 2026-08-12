# NovelEngine

A reusable **visual novel engine** for [Godot 4.7+](https://godotengine.org/) with **C#**.

适用于 Godot 4.7+ 的可复用**视觉小说引擎**，基于 C#。

## Features / 功能

- 🎭 **Character system** — multi-slot sprites (left/center/right), expressions, fade transitions
- 💬 **Dialogue box** — typewriter text effect, character portrait & name display
- 🎵 **Audio** — BGM and CV playback with volume control
- 🌅 **Backgrounds** — instant or transition-based background switching
- ✨ **Effects** — screen fade (in/out), camera shake
- ⏱️ **Timer** — countdown timer system (MM:SS display, create/start/stop/hide)
- 🔔 **Notifications** — typed popups (normal, evidence, relationship, warning, system)
- 🔀 **Branching** — if/elseif/else/endif conditional logic with variable comparison
- 🏷️ **Labels & jumps** — goto and subroutine (call/return) flow control
- 🎞️ **Video** — OGV/WebM video playback
- 📜 **Text-based scripts** — easy-to-write `.txt` script format
- 📦 **Data-driven** — character & portrait config via JSON files

## Quick Start / 快速开始

### Prerequisites / 前置条件

- [Godot 4.7+](https://godotengine.org/download) with .NET support
- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

### Getting Started / 开始使用

1. **Clone or download** this repository.
2. **Open** the project in Godot (select `project.godot`).
3. **Build** the C# solution (Godot will prompt you).
4. **Run** the demo scene (`scenes/Main.tscn`) to see the engine in action.
5. **Read** the docs:
   - `docs/GETTING_STARTED.md` — 5-minute setup guide
   - `docs/SCRIPT_COMMANDS.md` — complete script command reference
   - `docs/ASSET_IMPORT_GUIDE.md` — how to import your own assets

## Project Structure / 项目结构

```
NovelEngine/
├── scripts/
│   ├── core/        # Engine core: ScriptPlayer, ScriptLoader, VariableManager
│   ├── commands/     # 25 script command data classes
│   ├── data/        # Data structures (ChoiceOption, NotificationType, etc.)
│   ├── managers/    # Runtime managers (Audio, Background, Character, etc.)
│   ├── ui/          # UI components (DialogueBox, ChoiceUI, etc.)
│   ├── character/   # CharacterSlot
│   ├── timer/       # TimerManager, GameTimer
│   └── video/       # VideoManager
├── scenes/          # Godot scene files (.tscn)
├── resources/       # Game resources (characters, portraits, BGM, CV, sprites, etc.)
├── demo/            # Demo script showing all commands
└── docs/            # Documentation
```

## Script Format / 脚本格式

Scripts are `.txt` files with a simple command syntax:

```
# Dialogue
character_id: Hello! This is dialogue text.

# Commands
@bg classroom
@bgm peaceful_theme
@show hero happy center 1.0
@fadein 1.0 black
@wait 2.0

# Choices
@choice
Option Text|target_label
@endchoice

# Branching
@if score >= 10
    narrator: High score!
@else
    narrator: Keep trying!
@endif
```

See `docs/SCRIPT_COMMANDS.md` for the full reference.

## Configuration / 配置

### Characters / 角色

Edit `resources/characters/characters.json`:

```json
{
  "characters": [
    { "id": "hero", "name": "Hero", "portraitPath": "res://resources/characters/portraits/hero_portrait.png" }
  ]
}
```

### Portraits / 立绘

Edit `resources/portraits/portraits.json`:

```json
{
  "portraits": [
    { "characterId": "hero", "expression": "normal", "path": "res://resources/sprites/hero/hero_normal.png" }
  ]
}
```

### Resource Paths / 资源路径

Modify `EngineConfig` static fields in `scripts/core/EngineConfig.cs` to customize all resource paths.

## License / 许可证

MIT License — see `LICENSE` file.

This engine is free to use for personal and commercial projects.

本引擎可免费用于个人和商业项目。
