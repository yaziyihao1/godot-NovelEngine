# Getting Started / 快速上手

A 5-minute guide to creating your first visual novel with NovelEngine.

用 NovelEngine 在 5 分钟内创建你的第一部视觉小说。

---

## 1. Requirements / 环境要求

| Software | Version |
|----------|---------|
| [Godot Engine](https://godotengine.org/download) | 4.7+ (**.NET version**) |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0 |

> ⚠️ **Important**: Download the **.NET** edition of Godot, not the standard edition. The engine is written in C#.

---

## 2. Open the Project / 打开项目

1. Launch Godot
2. Click **Import** or **Open**
3. Navigate to the `NovelEngine/` folder
4. Select `project.godot`
5. Wait for Godot to detect the C# project and prompt you to **Build**
6. Click **Build** — this compiles all engine scripts

> If the Build button doesn't appear: open `res://scripts/core/ScriptPlayer.cs` and make a trivial edit (add a space), save, and Godot will trigger the build.

---

## 3. Run the Demo / 运行演示

1. Press **F5** or click the **Run Project** button (▶)
2. The demo script plays automatically, showcasing all engine features
3. **Left-click** or press **Space** to advance through dialogue
4. During choices, click the option text to select

The demo script is at `res://demo/demo_script.txt` — read it to see how every command is used.

---

## 4. Create Your First Script / 创建你的第一个剧本

Create a new `.txt` file in `demo/`:

```
res://demo/my_story.txt
```

Write your script:

```
# My Story / 我的故事

@bg classroom
@bgm peaceful_theme

narrator: Once upon a time...
narrator: 很久很久以前...

hero: Hello! I'm here!
hero: 你好！我在这里！

@choice
Say hello back|hello
Ignore him|ignore
@endchoice

@label hello
hero: Nice to meet you!
@jump end_story

@label ignore
hero: ... (He looks sad.)
@jump end_story

@label end_story
narrator: The End
@fadeout 2.0
```

To load this script, change `ScriptLoader` call in `ScriptPlayer.cs`:

```csharp
commands = loader.Load("my_story.txt");
```

Or customize the script directory via `EngineConfig.cs`:

```csharp
EngineConfig.ScriptDirectory = "res://demo/";
```

---

## 5. Add Your Own Characters / 添加你的角色

### Step 1: Define character in `resources/characters/characters.json`

```json
{
  "characters": [
    {
      "id": "hero",
      "name": "John",
      "portraitPath": "res://resources/characters/portraits/hero_portrait.png"
    },
    {
      "id": "heroine",
      "name": "Mary",
      "portraitPath": "res://resources/characters/portraits/heroine_portrait.png"
    }
  ]
}
```

| Field | Description |
|-------|-------------|
| `id` | Used in scripts (`hero: text`) and `@show` commands |
| `name` | Display name in the dialogue box |
| `portraitPath` | Small portrait icon in the dialogue box corner |

### Step 2: Define sprites in `resources/portraits/portraits.json`

```json
{
  "portraits": [
    {
      "characterId": "hero",
      "expression": "normal",
      "path": "res://resources/sprites/hero/hero_normal.png"
    },
    {
      "characterId": "hero",
      "expression": "happy",
      "path": "res://resources/sprites/hero/hero_happy.png"
    }
  ]
}
```

| Field | Description |
|-------|-------------|
| `characterId` | Which character this sprite belongs to |
| `expression` | Expression name (used in `@show` and `@expression`) |
| `path` | Full `res://` path to the sprite image |

### Step 3: Place sprite images

Put your `.png` sprite files in `resources/sprites/<character_id>/`.

Example structure:
```
resources/sprites/hero/
├── hero_normal.png
├── hero_happy.png
├── hero_angry.png
├── hero_sad.png
└── hero_fear.png
```

---

## 6. Add Backgrounds & Music / 添加背景和音乐

### Backgrounds
- Format: `.png` (configurable in `EngineConfig.cs`)
- Location: `resources/backgrounds/`
- Usage: `@bg filename_without_extension`

### BGM
- Format: `.wav` (configurable)
- Location: `resources/bgm/`
- Usage: `@bgm filename_without_extension`

---

## 7. Customize Paths / 自定义路径

All resource paths are in `scripts/core/EngineConfig.cs`:

```csharp
public static string ScriptDirectory   = "res://demo/";
public static string BackgroundDirectory = "res://resources/backgrounds/";
public static string BgmDirectory      = "res://resources/bgm/";
public static string CvDirectory       = "res://resources/cv/";
public static string SpriteDirectory   = "res://resources/sprites/";
public static string VideoDirectory    = "res://resources/videos/";
```

Change these before loading scripts to point to your own directories.

---

## Next Steps / 下一步

- 📖 **`SCRIPT_COMMANDS.md`** — Complete command reference with examples
- 🎨 **`ASSET_IMPORT_GUIDE.md`** — Detailed guide for importing and organizing assets
- 🔧 **`EngineConfig.cs`** — Customize all resource paths and file extensions
- 📁 **`demo/demo_script.txt`** — Full demo script covering every command

---

## Troubleshooting / 常见问题

**Q: Godot says "Cannot find .NET SDK"?**
A: Download and install [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0), then restart Godot.

**Q: Build errors about missing types?**
A: Try **Project → Reload Current Project** or restart Godot. Make sure you're using the .NET edition.

**Q: Characters don't appear?**
A: Check that:
1. Character ID in script matches `characters.json`
2. Expression name in `@show` matches `portraits.json`
3. Sprite image file exists at the path in `portraits.json`

**Q: Background/BGM doesn't load?**
A: Make sure the file extension matches what's configured in `EngineConfig` (default: `.png` for backgrounds, `.wav` for BGM).
