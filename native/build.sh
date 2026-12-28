#!/bin/sh
# Builds tonearm_engine.dll. Needs MSYS2 mingw64 g++ and FFmpeg dev files in .tools/ffmpeg.
set -e
cd "$(dirname "$0")"
export PATH=/c/msys64/mingw64/bin:$PATH
mkdir -p obj bin
FF=../.tools/ffmpeg
[ -f obj/rubberband.o ] || g++ -std=c++17 -O3 -ffast-math -DNDEBUG -DNOMINMAX -c vendor/rubberband/single/RubberBandSingle.cpp -o obj/rubberband.o &
[ obj/miniaudio.o -nt build.sh ] || gcc -O2 -DNDEBUG -c miniaudio_impl.c -o obj/miniaudio.o &
g++ -std=c++17 -O2 -Wall -Wno-unused-function -I$FF/include -c engine.cpp -o obj/engine.o
wait
g++ -shared -static -static-libgcc -static-libstdc++ -s -o bin/tonearm_engine.dll obj/engine.o obj/rubberband.o obj/miniaudio.o \
  $FF/lib/libavformat.dll.a $FF/lib/libavcodec.dll.a $FF/lib/libavutil.dll.a $FF/lib/libswresample.dll.a -lole32 -lwinmm
cp -u $FF/bin/avcodec-62.dll $FF/bin/avformat-62.dll $FF/bin/avutil-60.dll $FF/bin/swresample-6.dll bin/
ls -la bin
