# Development

Build on Windows with Visual Studio 2022, the .NET desktop development workload, the .NET Framework 4.8.1 developer/targeting pack, NuGet, PowerShell 7, and the .NET 10 SDK for checks:

```powershell
nuget restore tb-vol-scroll.sln -NonInteractive
dotnet run --project Tests/LocalizationChecks.csproj
msbuild tb-vol-scroll.sln /p:Configuration=Release /m
pwsh -File scripts/Package.ps1
```

The application stays on .NET Framework; .NET 10 is only a test tool. Release output is AnyCPU with `Prefer32Bit=false`. Confirmed support is for Intel/AMD PCs (x86-based) running 64-bit Windows 11. An IL-only PE file may report an x86 machine header while running as a 64-bit process. AnyCPU is a build setting, not a compatibility guarantee. ARM is unsupported, although the app may work on some setups; feedback is welcome through [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues). Check the CLI flags and actual running process, not the PE machine field alone.

## Translations

Catalogs are embedded from `Classes/Localization/*.xml`. English strings are keys. Keep matching keys, preserve format placeholders, and run the checks after changing any text. UI bindings are separate from designer files; runtime messages use `Localization.Get` or `Localization.Format`. Windows supplies native dialog labels, installed fonts, and device names.

## Documentation translations

English is the source of truth for the README and release notes. Whenever English content changes:

- Update all five corresponding translations (Simplified Chinese, Traditional Chinese, Japanese, Korean, and Russian) in the same change. Keep README content, section order, language navigation, links, requirements, and feature details aligned with the current English README; adjust relative links for each file's location.
- Update every translated section of the affected release-note file and, when publishing or editing GitHub release notes, every language section of that release. Match the English points and level of detail, including additions and removals.
- Compare each complete translation with the final English version before considering the change complete. Verify link destinations, shortcuts, numeric values, compatibility wording, and translation-review notices. After publication, reread the affected GitHub pages to confirm all languages were updated.

## Windows build privacy

Debug and Release disable symbol generation and map source paths to a virtual root. To check a local build after compiling, run `dotnet run --file scripts/Verify-BuildPrivacy.cs -- bin/Debug` or use `bin/Release`. Clean older output first. The two unsigned vendored AudioSwitcher DLLs have had their CodeView records and PDB paths removed from the PE files. Their managed code and upstream license attribution are preserved.

Packaging verifies the unsigned executable, build output, and final ZIP, including the DLLs embedded by Costura. GitHub Actions checks Debug and Release and uploads only the audited ZIP and checksum. Keep build provenance and detailed development traces in private build records.

## Candidate and stable releases

CI builds and packages a portable ZIP plus its SHA-256 hash. Download a candidate from Actions, or publish the identical artifact as a GitHub prerelease. Use a tag such as `v4.2.1-rc.1` for a candidate and set its file and informational versions to the intended stable version. The managed assembly version stays at `4.2.0.0` to preserve the .NET Framework settings directory for an in-place update. App update checks exclude prereleases.

Stable publication requires the checklist in [ACCEPTANCE.md](ACCEPTANCE.md), recorded results on supported Intel/AMD PCs running 64-bit Windows 11, and matching ZIP hashes. Tag the tested commit as `v4.2.1`; upload the tested ZIP and checksum without rebuilding. Use the six-language release notes, removing the candidate-status paragraph only when acceptance is complete. If code or packaged files change, create another candidate and repeat affected checks. ARM testing is optional and is not a release requirement. Never publish a stable build solely because CI passed.
