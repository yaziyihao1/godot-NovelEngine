# Asset Import Guide / 资源导入指南

How to organize, import, and configure assets for your visual novel project.

如何为你的视觉小说项目组织、导入和配置资源。

---

## Directory Overview / 目录概览

```
resources/
├── backgrounds/        # Background images (.png)
├── bgm/                # Background music (.wav, .mp3, .ogg)
├── cv/                 # Character voices / sound effects (.wav, .mp3, .ogg)
├── characters/
│   ├── characters.json # Character definitions (ID, name, portrait icon)
│   └── portraits/      # Dialogue box portrait icons (.png)
├── portraits/
│   └── portraits.json  # Portrait/expression sprite mappings
├── sprites/            # Character standing sprites (.png)
│   ├── hero/
│   │   ├── hero_normal.png
│   │   ├── hero_happy.png
│   │   └── ...
│   └── heroine/
│       └── ...
├── videos/             # Video files (.ogv, .webm)
├── fonts/              # Custom fonts (.ttf, .otf)
└── icons/              # Notification type icons (.png)
```

---

## Character Setup / 角色设置

### 1. Character Database (`characters.json`)

Defines every character that can speak in the game.

```json
{
  "characters": [
    {
      "id": "hero",
      "name": "Protagonist",
      "portraitPath": "res://resources/characters/portraits/hero_portrait.png"
    },
    {
      "id": "heroine",
      "name": "Heroine",
      "portraitPath": "res://resources/characters/portraits/heroine_portrait.png"
    }
  ]
}
```

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| `id` | string | Yes | Short identifier, used in scripts (`hero: text`), lowercase recommended |
| `name` | string | Yes | Display name shown in the dialogue box |
| `portraitPath` | string | Yes | `res://` path to a small portrait icon (shown in dialogue box) |

> 💡 **Tip**: If `id` is `narrator`, no name or portrait is displayed — useful for narration.

### 2. Portrait Database (`portraits.json`)

Maps `character_id + expression` pairs to sprite image files.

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
    },
    {
      "characterId": "hero",
      "expression": "angry",
      "path": "res://resources/sprites/hero/hero_angry.png"
    }
  ]
}
```

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| `characterId` | string | Yes | Links to `characters.json` `id` |
| `expression` | string | Yes | Expression name, used in `@show hero happy` and `@expression hero happy` |
| `path` | string | Yes | `res://` path to the full-body sprite image |

### 3. Sprite Images / 立绘图片

**Recommended specifications:**
| Attribute | Recommendation |
|-----------|---------------|
| Format | PNG (supports transparency) |
| Resolution | 1080-1440px height |
| Background | Transparent |
| Positioning | Character centered in frame |

**Naming convention:**
```
{character_id}_{expression}.png
```
Example: `hero_happy.png`, `heroine_sad.png`

**Position slots:** Each character can appear in `left`, `center`, or `right` position on screen.

---

## Background Images / 背景图片

**Specifications:**
| Attribute | Recommendation |
|-----------|---------------|
| Format | PNG (JPG also works) |
| Resolution | 1920×1080 (matches 16:9 default) |
| Naming | `{scene_name}.png` (e.g., `classroom.png`) |

**Usage in script:**
```
@bg classroom     # loads resources/backgrounds/classroom.png
@bg night_city    # loads resources/backgrounds/night_city.png
```

**File extension:** The `.png` extension is configured via `EngineConfig.BackgroundExtension`. Change to `.jpg` if preferred.

---

## Audio / 音频

### Background Music (BGM)

| Attribute | Recommendation |
|-----------|---------------|
| Format | WAV, MP3, OGG |
| Looping | Enable loop in Godot import settings |
| Volume | Normalize to -6dB to -3dB peak |

**Usage:**
```
@bgm peaceful_theme    # loads resources/bgm/peaceful_theme.wav
@volumebgm -10         # lower volume
@stopbgm               # stop playback
```

### Character Voice (CV)

| Attribute | Recommendation |
|-----------|---------------|
| Format | WAV, MP3, OGG (mono) |
| Length | Short clips (1-10 seconds) |
| Volume | Normalize to -3dB peak |

**Usage:**
```
@cv hero_line_01       # loads resources/cv/hero_line_01.wav
@volumecv -5           # adjust volume
@stopcv                # stop playback
```

---

## Video / 视频

**Specifications:**
| Attribute | Recommendation |
|-----------|---------------|
| Format | OGV (Theora+Vorbis) or WebM |
| Resolution | 1920×1080 (16:9) |
| Codec | Theora (OGV) or VP8/VP9 (WebM) |

> ⚠️ Godot requires OGV (Theora) or WebM format. Convert MP4 files with:
> - **FFmpeg**: `ffmpeg -i input.mp4 -c:v libtheora -c:a libvorbis output.ogv`
> - **HandBrake**: Select "WebM" or "OGV" preset

**Usage:**
```
@video opening          # loads resources/videos/opening.ogv
```

---

## Icons / 图标

Notification icons go in `resources/icons/`. Each notification type expects a matching icon:

| Notification Type | Icon File |
|-------------------|-----------|
| `normal` | `notify_normal.png` |
| `evidence` | `notify_evidence.png` |
| `warning` | `notify_warning.png` |
| `relationship` | `notify_relationship.png` |
| `system` | `notify_system.png` |

Icons should be ~64×64 pixels, PNG format.

---

## Fonts / 字体

Place `.ttf` or `.otf` font files in `resources/fonts/`.

For CJK (Chinese/Japanese/Korean) text support, consider these open-source fonts:
- [Noto Sans CJK](https://github.com/googlefonts/noto-cjk) (Google)
- [Source Han Sans / 思源黑体](https://github.com/adobe-fonts/source-han-sans) (Adobe)
- [Sarasa Gothic / 更纱黑体](https://github.com/be5invis/Sarasa-Gothic)

---

## Customizing File Extensions / 自定义文件扩展名

Modify `scripts/core/EngineConfig.cs` to use different audio/image formats:

```csharp
// Use .ogg for all audio
EngineConfig.BgmExtension = ".ogg";
EngineConfig.CvExtension = ".ogg";

// Use .jpg for backgrounds
EngineConfig.BackgroundExtension = ".jpg";

// Use .webm for video
EngineConfig.VideoExtension = ".webm";
```

---

## Godot Import Settings / Godot 导入设置

After placing assets in `resources/`, Godot auto-imports them. You can fine-tune import settings:

1. Select the file in Godot's **FileSystem** dock
2. Switch to the **Import** tab
3. Adjust settings for your target platform

### Recommended Import Settings

**Textures (backgrounds, sprites):**
- Filter: On (for smooth scaling)
- Compress: VRAM Compressed (saves memory)

**Audio:**
- Loop: On (for BGM), Off (for CV)
- Mode: Stream (for long BGM), Sample (for short CV)
