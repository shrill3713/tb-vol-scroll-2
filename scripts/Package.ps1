param(
    [string]$BuildDirectory = 'bin/Release',
    [string]$OutputDirectory = 'artifacts'
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$exe = Join-Path $BuildDirectory 'tb-vol-scroll-2.exe'
$version = [Version][Diagnostics.FileVersionInfo]::GetVersionInfo((Resolve-Path $exe).ProviderPath).FileVersion
if ($version -ne [Version]'4.2.1.0') { throw 'Unexpected release version.' }
if ((Get-AuthenticodeSignature $exe).Status -ne 'NotSigned') { throw 'Expected an unsigned application executable.' }

$verify = Join-Path $PSScriptRoot 'Verify-BuildPrivacy.cs'
dotnet run --file $verify -- $BuildDirectory
if ($LASTEXITCODE -ne 0) { throw 'Build privacy audit failed.' }

$work = Join-Path ([IO.Path]::GetTempPath()) ('tb-vol-scroll-package-' + [Guid]::NewGuid())
$stage = New-Item (Join-Path $work 'payload') -ItemType Directory -Force
try {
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
        (Join-Path $stage.FullName 'LICENSES.txt'),
        ($noticeSections -join "`n`n"),
        [Text.UTF8Encoding]::new($false)
    )

    $name = "tb-vol-scroll-2-$($version.ToString(3))-portable.zip"
    $zip = Join-Path $work $name
    Compress-Archive -Path (Join-Path $stage.FullName '*') -DestinationPath $zip
    dotnet run --file $verify -- $zip
    if ($LASTEXITCODE -ne 0) { throw 'Portable ZIP privacy audit failed.' }

    $hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant()
    "$hash  $name" | Set-Content "$zip.sha256" -Encoding ascii
    $destination = New-Item $OutputDirectory -ItemType Directory -Force
    Move-Item $zip, "$zip.sha256" -Destination $destination.FullName -Force
    Write-Output (Join-Path $destination.FullName $name)
} finally {
    Remove-Item $work -Recurse -Force
}
