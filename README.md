# Tonearm

A native Windows music player.

## Download

1. Get `Tonearm-<version>-win-x64.zip` from the [latest release](https://github.com/MaxmilianMasawe/tonearm/releases/latest).
2. Unzip it anywhere and keep the files together.
3. Run `Tonearm.exe`. Nothing needs to be installed.

Needs 64-bit Windows 10 (version 2004) or later. The app is not code-signed, so Windows may show a SmartScreen warning the first time.

## Features

- **Formats:** anything FFmpeg can decode, including MP3, FLAC, M4A/AAC/ALAC, OGG, Opus, WAV, WMA, AIFF, APE, WavPack, DSD, AC3, DTS and tracker modules. DRM-protected files cannot be played.
- **Speed and pitch:** independent, any value from 10 to 400 percent. At 100/100 the sound is passed through untouched.
- **Lyrics:** time-synced when available. Automatic, per song, or for the whole library in *Lyrics finder*. Read them following the song, or as a still page you scroll yourself. Uncertain matches are kept for you to check instead of being applied.

Your library, lyrics and settings are stored in `%LocalAppData%\Tonearm`. Music files are never modified.

## Code

| Path | What |
| --- | --- |
| `native/engine.cpp` | Audio engine (C++): FFmpeg decoding, Rubber Band stretching, miniaudio output, gapless queue |
| `src/Core` | Library, player, lyrics search, theme (C#) |
| `src/Views`, `src/Controls` | Interface (WPF) |
| `tests` | `engine_test.py` measures real engine output; `LyricsTest` checks name clean-up and lyrics matching |

Rebuild with `.\build.ps1`, even while Tonearm is open; the new version starts next time (add `-Native` to recompile the engine). `.\release.ps1` packs the downloadable zip. Both need the .NET SDK, FFmpeg and packages in `.tools`, which is not part of this repository.

## Licences

Rubber Band is GPL-2.0-or-later, so the app as a whole can only be passed on to others under the GPL. FFmpeg is used under the LGPL, miniaudio is public domain / MIT-0, and the Onest and Bricolage Grotesque fonts are under the SIL Open Font License. Lyrics come from lrclib.net and lyrics.ovh.
