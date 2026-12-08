# Development

Build on Windows with Visual Studio 2022, the .NET desktop development workload, the .NET Framework 4.8.1 developer/targeting pack, NuGet, and the .NET 10 SDK for checks:

```powershell
nuget restore tb-vol-scroll.sln -NonInteractive
dotnet run --project Tests/LocalizationChecks.csproj
msbuild tb-vol-scroll.sln /p:Configuration=Release /m
powershell -File scripts/Package.ps1
```

The application stays on .NET Framework; .NET 10 is only a test tool. Release output is AnyCPU with `Prefer32Bit=false`. An IL-only PE file may report an x86 machine header while still running natively on ARM64. Check the CLI flags and actual running process, not the PE machine field alone.

## Translations

Catalogs are embedded from `Classes/Localization/*.xml`. English strings are keys. Keep matching keys, preserve format placeholders, and run the checks after changing any text. UI bindings are separate from designer files; runtime messages use `Localization.Get` or `Localization.Format`. Windows supplies native dialog labels, installed fonts, and device names.

## Candidate and stable releases

CI builds and packages a portable ZIP plus its SHA-256 hash. Download a candidate from Actions, or publish the identical artifact as a GitHub prerelease. The first candidate uses tag `v4.2.0-rc.1`, while assembly/file version remains `4.2.0.0` for the final binary. App update checks exclude prereleases.

Stable publication requires the checklist in [ACCEPTANCE.md](ACCEPTANCE.md), recorded results for both architectures, and matching ZIP hashes. Tag the tested commit as `v4.2.0`; upload the tested ZIP and checksum without rebuilding. Use the six-language release notes, removing the candidate-status paragraph only when acceptance is complete. If code or packaged files change, create another candidate and repeat affected checks. Never publish a stable build solely because CI passed.
