param(
    [string]$BuildDirectory = 'bin/Release',
    [string]$OutputDirectory = 'artifacts',
    [string]$SourceCommit = ''
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Assert-AnyCpu([string]$Path) {
    $stream = [IO.File]::OpenRead((Resolve-Path $Path).ProviderPath)
    $reader = [IO.BinaryReader]::new($stream)
    try {
        $stream.Position = 0x3c
        $pe = $reader.ReadInt32()
        $stream.Position = $pe
        if ($reader.ReadUInt32() -ne 0x4550) { throw "Invalid PE: $Path" }
        $machine = $reader.ReadUInt16()
        $sections = $reader.ReadUInt16()
        $stream.Position = $pe + 20
        $optionalSize = $reader.ReadUInt16()
        $optional = $pe + 24
        $stream.Position = $optional
        $magic = $reader.ReadUInt16()
        if ($magic -ne 0x10b) { throw "Expected managed PE32 AnyCPU: $Path" }
        $stream.Position = $optional + 96 + 14 * 8
        $cliRva = $reader.ReadUInt32()
        $cliOffset = 0
        for ($i = 0; $i -lt $sections; $i++) {
            $stream.Position = $optional + $optionalSize + $i * 40 + 8
            $virtualSize = $reader.ReadUInt32()
            $virtualAddress = $reader.ReadUInt32()
            $rawSize = $reader.ReadUInt32()
            $rawOffset = $reader.ReadUInt32()
            if ($cliRva -ge $virtualAddress -and $cliRva -lt $virtualAddress + [Math]::Max($virtualSize, $rawSize)) {
                $cliOffset = $rawOffset + $cliRva - $virtualAddress
            }
        }
        if (!$cliRva -or !$cliOffset) { throw "Missing managed CLI header: $Path" }
        $stream.Position = $cliOffset + 16
        $flags = $reader.ReadUInt32()
        if ($machine -ne 0x14c -or !($flags -band 1) -or ($flags -band 0x20002)) {
            throw "Assembly must be IL-only AnyCPU without 32-bit preference: $Path (flags $flags)"
        }
    } finally { $reader.Dispose() }
}

$exe = Join-Path $BuildDirectory 'tb-vol-scroll-2.exe'
Assert-AnyCpu $exe
Get-ChildItem $BuildDirectory -Filter '*.dll' | ForEach-Object { Assert-AnyCpu $_.FullName }
if ([Diagnostics.FileVersionInfo]::GetVersionInfo((Resolve-Path $exe).ProviderPath).FileVersion -ne '4.2.0.0') {
    throw 'Unexpected release version'
}
$stage = Join-Path $OutputDirectory 'tb-vol-scroll-2-4.2.0'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item $stage -ItemType Directory -Force | Out-Null
# Dependencies and translations are embedded by Costura/the application build.
# Standalone Windows checks cover startup, settings, languages, and audio handlers.
Copy-Item $exe -Destination $stage
# Keep the distribution minimal while retaining complete notices and attribution.
$noticeSections = [Collections.Generic.List[string]]::new()
$noticeSections.Add("tb-vol-scroll-2 - Licenses and attribution notices")
$noticePaths = @('THIRD-PARTY-NOTICES.md', 'LICENSE') + @(
    Get-ChildItem licenses -File -Recurse | Sort-Object FullName | ForEach-Object { $_.FullName }
)
foreach ($path in $noticePaths) {
    $noticeSections.Add("=== $([IO.Path]::GetFileName($path)) ===`n`n" + [IO.File]::ReadAllText((Resolve-Path $path).ProviderPath))
}
Get-ChildItem packages -Directory | Sort-Object Name | ForEach-Object {
    $package = $_
    Get-ChildItem $package.FullName -File -Recurse | Where-Object { $_.Name -match '^(LICENSE|NOTICE|THIRD.PARTY)' } |
        Sort-Object FullName | ForEach-Object {
            $noticeSections.Add("=== $($package.Name)/$($_.Name) ===`n`n" + [IO.File]::ReadAllText($_.FullName))
        }
}
[IO.File]::WriteAllText(
    (Join-Path (Resolve-Path $stage).ProviderPath 'LICENSES.txt'),
    ($noticeSections -join "`n`n"),
    [Text.UTF8Encoding]::new($false)
)
$commit = $SourceCommit
if (!$commit) {
    $commit = git rev-parse HEAD
    if ($LASTEXITCODE -ne 0) { throw 'Cannot determine source commit' }
}
"Source commit: $commit`nVersion: 4.2.0`nAnyCPU, Prefer32Bit=false." |
    Set-Content (Join-Path $OutputDirectory 'tb-vol-scroll-2-4.2.0-build-info.txt') -Encoding utf8
$zip = Join-Path $OutputDirectory 'tb-vol-scroll-2-4.2.0-portable.zip'
Compress-Archive -Path "$stage/*" -DestinationPath $zip -Force
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead((Resolve-Path $zip).ProviderPath)
try {
    $entries = @($archive.Entries | ForEach-Object { $_.FullName } | Sort-Object)
    if (($entries -join ',') -cne 'LICENSES.txt,tb-vol-scroll-2.exe') {
        throw "Unexpected package contents: $($entries -join ', ')"
    }
} finally { $archive.Dispose() }
$hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant()
"$hash  $([IO.Path]::GetFileName($zip))" | Set-Content "$zip.sha256" -Encoding ascii
Write-Output $zip
