# Tonearm

Tonearm is a free music player for Windows that plays the music files on your own computer. Point it at your music folders and it builds a library you can browse, search and play.

What sets it apart is what you can do with a song while it plays: slow it down or speed it up without changing its key, change its key without changing its speed, and read along with lyrics that follow the music. That makes it handy for learning an instrument, practising singing, transcribing or learning a language, as well as for everyday listening.

There is no account, no adverts and no streaming.

![A song playing in Tonearm, with its cover on the left, time-synced lyrics on the right and a green stitched backdrop](docs/screenshots/lyrics.jpg)

## Download

1. Get `Tonearm-<version>-win-x64.zip` from the [latest release](https://github.com/MaxmilianMasawe/tonearm/releases/latest).
2. Unzip it anywhere and keep the files together.
3. Run `Tonearm.exe`. Nothing needs to be installed.

Needs 64-bit Windows 10 (version 2004) or later. The app is not code-signed, so Windows may show a SmartScreen warning the first time.

## Screenshots

The whole window changes with the cover of the song that is playing. These are all the same app.

| | |
| --- | --- |
| **Songs**<br>![The song list over a purple backdrop of butterflies](docs/screenshots/songs.jpg) | **Albums**<br>![A grid of album covers over strips of film](docs/screenshots/albums.jpg) |
| **Liked songs**<br>![The liked songs list in red, with light falling through window blinds](docs/screenshots/liked.jpg) | **Lyrics finder**<br>![The lyrics finder over a road at night, listing songs that still need lyrics](docs/screenshots/lyrics-finder.jpg) |

![The lyrics screen with rows of pixel-art space invaders, which also form the visualiser](docs/screenshots/lyrics-invaders.jpg)

## Features

**Your library**
- Browse by song, album or artist, and search everything.
- Make playlists, like songs, and arrange what plays next in a queue.
- Add music by choosing folders or by dragging files and folders into the window.

**Speed and pitch**
- Set each one separately, to any value from 10 to 400 percent, or link them so they move together like a record.
- Keep voices sounding natural when the pitch changes.
- At 100/100 the sound is passed through untouched.

**Lyrics**
- Found online automatically, one song at a time or for the whole library with *Lyrics finder*.
- Time-synced lyrics move with the music, and clicking a line jumps to it. Or switch to a still page and scroll it yourself.
- Wrong or missing lyrics can be searched for by hand, edited, or shifted in time. Uncertain matches are kept for you to check instead of being applied.
- Can be saved as `.lrc` files next to your music, so other players can use them.

**Playback**
- Plays anything FFmpeg can decode, including MP3, FLAC, M4A/AAC/ALAC, OGG, Opus, WAV, WMA, AIFF, APE, WavPack, DSD, AC3, DTS and tracker modules. DRM-protected files cannot be played.
- No gaps between songs, shuffle and repeat, a choice of sound output, and support for keyboard media keys.
- The window dresses to match the cover that is playing. There are 189 designs, from vinyl, marble, silk and stained glass to koi ponds, city skylines, needle meters, paper lanterns and black holes, each painted from the cover's own colours, light and shapes. They change the corners and panels too, and every design has its own pair of music graphs: 54 kinds of visualiser and 40 kinds of seek bar, such as pine trees, piano keys, guitar strings, candles and film strips. The cover picks one that suits it and that you have not seen recently. A switch in Settings turns this down to one calm colour.

## Keyboard

| Key | What it does |
| --- | --- |
| `Space` | Play or pause |
| `Left` / `Right` | Rewind or forward |
| `Ctrl` + `Left` / `Right` | Previous or next song |
| `[` / `]` | Speed down or up 1% (with `Shift`: 5%) |
| `-` / `=` | Pitch down or up 1% (with `Shift`: 5%) |
| `0` | Speed and pitch back to 100% |
| `Ctrl` + `Up` / `Down` | Volume |
| `M` | Mute |
| `Ctrl` + `L` | Lyrics |
| `Ctrl` + `Q` | Up next |
| `Ctrl` + `F` | Search |

## Your data

Your library, lyrics and settings are stored in `%LocalAppData%\Tonearm`. Music files are never modified.

To find lyrics, Tonearm sends the song's title, artist and length to lrclib.net, and the title and artist to lyrics.ovh if nothing is found there. You can turn off automatic lookup in Settings.

## Code

| Path | What |
| --- | --- |
| `native/engine.cpp` | Audio engine (C++): FFmpeg decoding, Rubber Band stretching, miniaudio output, gapless queue |
| `src/Core` | Library, player, lyrics search, theme (C#) |
| `src/Views`, `src/Controls` | Interface (WPF) |
| `tests` | `engine_test.py` measures real engine output; `LyricsTest` checks name clean-up and lyrics matching; `LookTest` checks how covers are read and that every design paints; `ScrollTest` measures scrolling in the real window |

Rebuild with `.\build.ps1`, even while Tonearm is open; the new version starts next time (add `-Native` to recompile the engine). `.\release.ps1` packs the downloadable zip. Both need the .NET SDK, FFmpeg and packages in `.tools`, which is not part of this repository.

## Licences

Rubber Band is GPL-2.0-or-later, so the app as a whole can only be passed on to others under the GPL. FFmpeg is used under the LGPL, miniaudio is public domain / MIT-0, and the Onest and Bricolage Grotesque fonts are under the SIL Open Font License. Lyrics come from lrclib.net and lyrics.ovh.
