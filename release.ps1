# Packs a ready-to-run Tonearm into dist\Tonearm-<version>-win-x64.zip, with the .NET runtime inside,
# so it starts on a PC that has nothing installed. The version comes from src\Tonearm.csproj.
# Works on a copy of the source and never touches dist\Tonearm. Uses the engine already in native\bin
# (.\build.ps1 -Native rebuilds it), the packages in .tools\nuget, and the licence texts from MSYS2.
$ErrorActionPreference = 'Stop'
$tools = "$PSScriptRoot\.tools"; $work = "$PSScriptRoot\dist\release-work"
$env:DOTNET_ROOT = "$tools\dotnet"; $env:NUGET_PACKAGES = "$tools\nuget"; $env:DOTNET_CLI_HOME = "$tools\home"; $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'; $env:DOTNET_NOLOGO = '1'; $env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$version = ([xml](Get-Content "$PSScriptRoot\src\Tonearm.csproj" -Raw)).SelectSingleNode('//Version').InnerText
$zip = "$PSScriptRoot\dist\Tonearm-$version-win-x64.zip"; $app = "$work\Tonearm"

function Copy-Tree($from, $to, [string[]]$skip = @()) {
  $a = @($from, $to, '/E', '/NFL', '/NDL', '/NJH', '/NJS', '/NP', '/R:2', '/W:1'); if ($skip) { $a += '/XD'; $a += $skip }
  & robocopy.exe @a | Out-Null
  if ($LASTEXITCODE -ge 8) { throw "Could not copy $from" }
}

if (Test-Path $work) { Remove-Item -Recurse -Force $work }
Copy-Tree "$PSScriptRoot\src" "$work\src" @("$PSScriptRoot\src\bin", "$PSScriptRoot\src\obj")
Copy-Tree "$PSScriptRoot\native\bin" "$work\native\bin"

# AppRelative makes Tonearm.exe use the runtime folder beside it, whatever is installed on the PC.
& "$tools\dotnet\dotnet.exe" publish "$work\src\Tonearm.csproj" -c Release -o $app -v q --nologo `
  "-p:RestoreSources=$tools\nuget" -p:DebugType=none -p:AppHostDotNetSearch=AppRelative -p:AppHostRelativeDotNet=runtime
if ($LASTEXITCODE) { throw 'The app failed to build.' }

$rt = (Get-ChildItem "$tools\dotnet\shared\Microsoft.WindowsDesktop.App" -Directory | Sort-Object { [version]$_.Name } | Select-Object -Last 1).Name
foreach ($p in "host\fxr\$rt", "shared\Microsoft.NETCore.App\$rt", "shared\Microsoft.WindowsDesktop.App\$rt") { Copy-Tree "$tools\dotnet\$p" "$app\runtime\$p" }

$lic = "$app\licenses"; New-Item -ItemType Directory -Force $lic | Out-Null
$rb = "$PSScriptRoot\native\vendor\rubberband"; $gcc = 'C:\msys64\mingw64\share\licenses\gcc-libs'
$texts = @{
  'GPL-3.0.txt' = "$gcc\COPYING3"; 'GCC-runtime-exception.txt' = "$gcc\COPYING.RUNTIME"; 'FFmpeg-LGPL-3.0.txt' = "$tools\ffmpeg\LICENSE.txt"
  'RubberBand-GPL-2.0.txt' = "$rb\COPYING"; 'KissFFT.txt' = "$rb\src\ext\kissfft\COPYING"; 'Speex.txt' = "$rb\src\ext\speex\COPYING"
  'miniaudio.txt' = "$PSScriptRoot\native\vendor\miniaudio\LICENSE"; 'Onest-OFL.txt' = "$PSScriptRoot\src\Fonts\Onest-OFL.txt"; 'Bricolage-OFL.txt' = "$PSScriptRoot\src\Fonts\Bricolage-OFL.txt"
  'dotnet-LICENSE.txt' = "$tools\dotnet\LICENSE.txt"; 'dotnet-ThirdPartyNotices.txt' = "$tools\dotnet\ThirdPartyNotices.txt"
}
foreach ($t in $texts.GetEnumerator()) { Copy-Item $t.Value "$lic\$($t.Key)" }

@"
Tonearm $version

Keep all the files in this folder together and run Tonearm.exe. Nothing needs to be installed.
Needs 64-bit Windows 10 (version 2004) or later. To remove it, delete this folder and %LocalAppData%\Tonearm.

Source code: https://github.com/MaxmilianMasawe/tonearm

This package as a whole is distributed under the GNU GPL, version 3 or later; it comes with no warranty.
It includes Rubber Band (GPL-2.0-or-later), FFmpeg n8.1.4-49-gaa9f7a5289 (LGPL-3.0-or-later, https://ffmpeg.org, unmodified build from
https://github.com/BtbN/FFmpeg-Builds), miniaudio, KissFFT, Speex, the .NET runtime, CommunityToolkit.Mvvm (MIT),
Microsoft.Data.Sqlite (MIT), SQLitePCLRaw (Apache-2.0), and the Onest and Bricolage Grotesque fonts (OFL-1.1).
The licence texts are in the licenses folder.
"@ | Set-Content "$app\README.txt" -Encoding ascii

if (Test-Path $zip) { Remove-Item -Force $zip }
& "$env:SystemRoot\System32\tar.exe" -a -c -f $zip -C $work Tonearm
if ($LASTEXITCODE) { throw 'The zip could not be made.' }
Remove-Item -Recurse -Force $work
"Packed: $zip ($([math]::Round((Get-Item $zip).Length / 1MB)) MB)"
"SHA256: $((Get-FileHash $zip).Hash)"
