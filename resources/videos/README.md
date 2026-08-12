# Videos

Place your video files here.

## Supported Formats
- OGV (Theora/Vorbis, recommended for Godot)
- WebM (VP8/VP9)

## Naming Convention
Use descriptive names like `opening.ogv`, `ending.ogv`, etc.
The engine loads videos by name (without extension).

## Placeholder
No placeholder video is provided. You can create placeholder videos using:
- FFmpeg: `ffmpeg -f lavfi -i color=c=black:d=1 -c:v libtheora -q:v 7 placeholder.ogv`
