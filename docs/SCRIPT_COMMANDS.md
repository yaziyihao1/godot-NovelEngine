# Script Commands Reference / 脚本命令参考

Complete reference for all commands available in NovelEngine `.txt` scripts.

适用于 NovelEngine `.txt` 脚本中所有可用命令的完整参考。

---

## Overview / 概述

Scripts are `.txt` files placed in the configured `ScriptDirectory` (default: `res://demo/`). Each line is one of:

- **Dialogue**: `character_id: Display text`
- **Command**: `@command_name [parameters...]`
- **Comment**: `# comment text` (ignored by parser)
- **Blank line**: (ignored, for readability)

Commands are case-sensitive. Use lowercase for command names.

---

## Dialogue / 对话

```
character_id: This is what the character says.
```

- `character_id` must match an entry in `characters.json`
- `character_id` of `narrator` displays no name/portrait (pure narration)
- Dialogue is **blocking** — the game waits for player click to advance
- Supports BBCode color tags: `[color=#ff0000]red text[/color]`

```
hero: Hello World!
narrator: This is narration with no speaker name.
heroine: 你好世界！
```

---

## Blocking Commands / 阻塞命令

### @choice / @endchoice

Displays a choice menu and waits for player selection.

```
@choice
Choice Text 1|target_label_1
Choice Text 2|target_label_2
Choice Text 3|target_label_3
@endchoice
```

- Each option is on its own line between `@choice` and `@endchoice`
- Format: `Display Text|label_name`
- When clicked, jumps to the corresponding `@label`
- **Blocking** — script execution pauses until a choice is selected

### @wait

Pauses execution for a number of seconds.

```
@wait 2.0
@wait 0.5
```

- Duration is in seconds (supports decimals)
- During wait, player cannot advance
- **Blocking** until the timer expires

---

## Background / 背景

### @bg

Changes the background image.

```
@bg classroom
@bg night_city
```

- Looks for `classroom.png` (or configured extension) in `BackgroundDirectory`
- Extension is configured via `EngineConfig.BackgroundExtension` (default `.png`)
- Transition is instantaneous (use `@fadein`/`@fadeout` for transition effects)

---

## Audio / 音频

### @bgm

Plays a background music track (loops automatically).

```
@bgm peaceful_theme
@bgm battle_theme
```

- Looks for `peaceful_theme.wav` (or configured extension) in `BgmDirectory`
- Extension is configured via `EngineConfig.BgmExtension` (default `.wav`)
- Cross-fades between tracks automatically

### @stopbgm

Stops the currently playing BGM.

```
@stopbgm
```

### @volumebgm

Sets BGM volume in decibels.

```
@volumebgm -10
@volumebgm 0
@volumebgm -20
```

- `0` = full volume, `-80` = silence
- Typical range: `-20` (quiet) to `0` (loud)

### @cv

Plays a character voice line (does not loop).

```
@cv hero_line_01
@cv heroine_laugh
```

- Looks for `hero_line_01.wav` (or configured extension) in `CvDirectory`
- Extension configured via `EngineConfig.CvExtension` (default `.wav`)
- CV playback is non-blocking — dialogue can appear while voice plays

### @stopcv

Stops the currently playing CV audio.

```
@stopcv
```

### @volumecv

Sets CV/voice volume in decibels.

```
@volumecv -5
@volumecv 0
```

---

## Characters / 角色

### @show

Displays a character sprite at a position.

```
@show hero normal center 1.0
@show heroine happy right 0.5
@show hero angry left
```

Parameters:
| Param | Required | Description |
|-------|----------|-------------|
| `character_id` | Yes | Must match entry in `characters.json` |
| `expression` | Yes | Must match portrait entry in `portraits.json` |
| `position` | Yes | `left`, `center`, or `right` |
| `fade_time` | No | Fade-in duration in seconds (default: 0) |

### @expression

Changes a visible character's expression without hiding/re-showing.

```
@expression hero angry
@expression heroine happy
```

- Character must already be visible (via `@show`)

### @hide

Hides a character with an optional fade-out.

```
@hide hero 1.0
@hide heroine 0.5
@hide hero
```

Parameters:
| Param | Required | Description |
|-------|----------|-------------|
| `character_id` | Yes | Character to hide |
| `fade_time` | No | Fade-out duration in seconds (default: 0) |

### @clear

Removes all characters from a position.

```
@clear left
@clear center
@clear right
```

---

## Screen Effects / 屏幕特效

### @fadein

Fades the screen from a solid color to transparent.

```
@fadein 1.0
@fadein 2.0 black
@fadein 1.5 white
```

| Param | Required | Description |
|-------|----------|-------------|
| `duration` | Yes | Fade duration in seconds |
| `color` | No | Fade color: `black` (default), `white`, or hex `#rrggbb` |

### @fadeout

Fades the screen to solid black (or specified color).

```
@fadeout 1.0
@fadeout 2.0
```

| Param | Required | Description |
|-------|----------|-------------|
| `duration` | Yes | Fade duration in seconds |

### @shake

Shakes the screen/camera.

```
@shake 0.5 10
@shake 1.0 20
```

| Param | Required | Description |
|-------|----------|-------------|
| `duration` | Yes | Shake duration in seconds |
| `intensity` | Yes | Shake amplitude in pixels |

---

## Timer / 计时器

### @time

Manages a countdown timer displayed on screen.

**Create a timer:**
```
@time demo_timer 30
```
Creates a 30-second timer named `demo_timer`. Starts paused.

**Start/stop/hide/show:**
```
@time demo_timer start
@time demo_timer stop
@time demo_timer hide
@time demo_timer show
```

**Add/subtract time:**
```
@time demo_timer +10
@time demo_timer -5
```

- Timer display shows MM:SS format
- Timer value is clamped at `>= 0`
- Creating a timer multiple times with the same name restarts it

---

## Variables & Branching / 变量与分支

### @set

Sets a variable to a value.

```
@set score=0
@set score=10
@set player_name=Alice
```

- Variable names are case-sensitive
- Values can be numbers (for comparison) or strings
- Variables are global and persist across script jumps

### @if / @elseif / @else / @endif

Conditional branching based on variable values.

```
@if score >= 10
    hero: Score is 10 or higher!
@elseif score >= 5
    hero: Score is between 5 and 9!
@else
    hero: Score is below 5!
@endif
```

**Supported operators:**
| Operator | Description |
|----------|-------------|
| `==` | Equal |
| `!=` | Not equal |
| `>` | Greater than |
| `<` | Less than |
| `>=` | Greater than or equal |
| `<=` | Less than or equal |

- Nesting is supported — each `@if` must have a matching `@endif`
- `@elseif` and `@else` are optional
- Indentation in examples is for readability only (not required by parser)

---

## Labels & Jumps / 标签与跳转

### @label

Defines a named jump target.

```
@label my_section
@label choice_good
```

- Label names are case-sensitive
- Duplicate labels produce a warning
- Labels consume no execution time

### @jump

Jumps to a label unconditionally.

```
@jump my_section
@jump after_choice
```

- If the label is not found, an error is logged

### @call / @return

Subroutine call and return (like a function call).

```
@call subroutine_name
...
hero: Back from subroutine!

@label subroutine_name
heroine: Inside the subroutine!
@return
```

- `@call` saves the return position, then jumps to the label
- `@return` returns to the position after the most recent `@call`
- Supports nested calls (stack-based, LIFO)
- `@return` without a matching `@call` produces an error

---

## Notifications / 通知

### @notify

Shows a popup notification on screen.

```
@notify normal This is a normal notification
@notify evidence New clue discovered!
@notify warning Time is running out!
@notify relationship Affection increased!
@notify system Save completed.
```

Available notification types:
| Type | Icon | Use case |
|------|------|----------|
| `normal` | 📋 | General information |
| `evidence` | 🔍 | Clue/item discovery |
| `warning` | ⚠️ | Danger/time alerts |
| `relationship` | ❤️ | Affection/relationship changes |
| `system` | ⚙️ | System messages |

---

## Video / 视频

### @video

Plays a video file.

```
@video opening
@video cutscene_01
```

- Looks for `opening.ogv` (or configured extension) in `VideoDirectory`
- Extension configured via `EngineConfig.VideoExtension` (default `.ogv`)
- Video plays fullscreen, script resumes after playback ends

---

## Quick Reference / 快速参考

| Command | Syntax | Blocking |
|---------|--------|----------|
| Dialogue | `id: text` | Yes |
| @bg | `@bg name` | No |
| @bgm | `@bgm name` | No |
| @stopbgm | `@stopbgm` | No |
| @volumebgm | `@volumebgm db` | No |
| @cv | `@cv id` | No |
| @stopcv | `@stopcv` | No |
| @volumecv | `@volumecv db` | No |
| @show | `@show id expr pos [fade]` | No |
| @expression | `@expression id expr` | No |
| @hide | `@hide id [fade]` | No |
| @clear | `@clear pos` | No |
| @fadein | `@fadein dur [color]` | No |
| @fadeout | `@fadeout dur` | No |
| @shake | `@shake dur intensity` | No |
| @wait | `@wait seconds` | Yes |
| @time | `@time name action` | No |
| @set | `@set name=value` | No |
| @if | `@if var op val` | No |
| @elseif | `@elseif var op val` | No |
| @else | `@else` | No |
| @endif | `@endif` | No |
| @label | `@label name` | No |
| @jump | `@jump label` | No |
| @call | `@call label` | No |
| @return | `@return` | No |
| @choice | `@choice ... @endchoice` | Yes |
| @notify | `@notify type text` | No |
| @video | `@video name` | No |
