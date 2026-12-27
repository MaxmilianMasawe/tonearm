# Rebuilds Tonearm into dist\Tonearm. Uses the private .NET SDK and FFmpeg files in .tools.
# Works while Tonearm is open: files in use are set aside, and the new version runs from the next start.
# Add -Native to recompile the audio engine too (needs MSYS2 with mingw64 g++ in C:\msys64).
param([switch]$Native)
$ErrorActionPreference = 'Stop'
$env:DOTNET_ROOT = "$PSScriptRoot\.tools\dotnet"; $env:NUGET_PACKAGES = "$PSScriptRoot\.tools\nuget"; $env:DOTNET_CLI_HOME = "$PSScriptRoot\.tools\home"; $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'; $env:DOTNET_NOLOGO = '1'; $env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
if ($Native) { & 'C:\msys64\usr\bin\sh.exe' "$PSScriptRoot/native/build.sh"; if ($LASTEXITCODE) { throw 'The audio engine failed to build.' } }
$new = "$PSScriptRoot\dist\new"; $app = "$PSScriptRoot\dist\Tonearm"
if (Test-Path $new) { Remove-Item -Recurse -Force $new }
& "$env:DOTNET_ROOT\dotnet.exe" publish "$PSScriptRoot\src\Tonearm.csproj" -c Release -o $new -v q --nologo
if ($LASTEXITCODE) { throw 'The app failed to build.' }
New-Item -ItemType Directory -Force $app | Out-Null
Get-ChildItem $app -Filter '*.old-*' | ForEach-Object { try { Remove-Item $_.FullName -Force } catch { } } # still in use: next time
foreach ($f in Get-ChildItem $new -File) {
  $to = Join-Path $app $f.Name
  if (Test-Path $to) {
    if ((Get-FileHash $to).Hash -eq (Get-FileHash $f.FullName).Hash) { continue }
    Rename-Item $to ($f.Name + '.old-' + [DateTime]::Now.Ticks)
  }
  Move-Item $f.FullName $to
}
Remove-Item -Recurse -Force $new
Get-ChildItem $app -Filter '*.old-*' | ForEach-Object { try { Remove-Item $_.FullName -Force } catch { } }
"Built: $app\Tonearm.exe"
