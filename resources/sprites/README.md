# Character Sprites (Standing Portraits)

Place your character standing sprites here.

## Directory Structure
```
sprites/
├── character_id/
│   ├── character_id_normal.png
│   ├── character_id_happy.png
│   ├── character_id_angry.png
│   ├── character_id_sad.png
│   └── character_id_fear.png
```

## Naming Convention
- Directory name = character ID (e.g., `hero`, `heroine`)
- File format: `{character_id}_{expression}.png`
- Standard expressions: `normal`, `happy`, `angry`, `sad`, `fear`
- You can add custom expressions and configure them in `resources/portraits/portraits.json`

## Supported Formats
- PNG (recommended, supports transparency)

## Resolution
There is no hard limit, but typical VN sprites are ~800-1200px tall.
The engine displays sprites in slots (left, center, right) at screen resolution.

## Placeholder
A simple colored rectangle PNG is provided as a placeholder.
Replace it with your own character art before shipping your game.
