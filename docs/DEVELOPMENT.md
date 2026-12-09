# Development

Build on Windows with Visual Studio 2022, the .NET desktop development workload, the .NET Framework 4.8.1 developer/targeting pack, NuGet, and the .NET 10 SDK for checks:

```powershell
nuget restore tb-vol-scroll.sln -NonInteractive
dotnet run --project Tests/LocalizationChecks.csproj
msbuild tb-vol-scroll.sln /p:Configuration=Release /m
powershell -File scripts/Package.ps1
```

The application stays on .NET Framework; .NET 10 is only a test tool. Release output is AnyCPU with `Prefer32Bit=false`. Confirmed support is for Intel/AMD PCs (x86-based) running 64-bit Windows 11. An IL-only PE file may report an x86 machine header while running as a 64-bit process. AnyCPU is a build setting, not a compatibility guarantee. ARM is unsupported, although the app may work on some setups; feedback is welcome through [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues). Check the CLI flags and actual running process, not the PE machine field alone.

## Translations

Catalogs are embedded from `Classes/Localization/*.xml`. English strings are keys. Keep matching keys, preserve format placeholders, and run the checks after changing any text. UI bindings are separate from designer files; runtime messages use `Localization.Get` or `Localization.Format`. Windows supplies native dialog labels, installed fonts, and device names.

## Documentation translations

English is the source of truth for the README and release notes. Whenever English content changes:

- Update all five corresponding translations (Simplified Chinese, Traditional Chinese, Japanese, Korean, and Russian) in the same change. Keep README content, section order, language navigation, links, requirements, and feature details aligned with the current English README; adjust relative links for each file's location.
- Update every translated section of the affected release-note file and, when publishing or editing GitHub release notes, every language section of that release. Match the English points and level of detail, including additions and removals.
- Compare each complete translation with the final English version before considering the change complete. Verify link destinations, shortcuts, numeric values, compatibility wording, and translation-review notices. After publication, reread the affected GitHub pages to confirm all languages were updated.

## Candidate and stable releases

CI builds and packages a portable ZIP plus its SHA-256 hash. Download a candidate from Actions, or publish the identical artifact as a GitHub prerelease. The first candidate uses tag `v4.2.0-rc.1`, while assembly/file version remains `4.2.0.0` for the final binary. App update checks exclude prereleases.

Stable publication requires the checklist in [ACCEPTANCE.md](ACCEPTANCE.md), recorded results on supported Intel/AMD PCs running 64-bit Windows 11, and matching ZIP hashes. Tag the tested commit as `v4.2.0`; upload the tested ZIP and checksum without rebuilding. Use the six-language release notes, removing the candidate-status paragraph only when acceptance is complete. If code or packaged files change, create another candidate and repeat affected checks. ARM testing is optional and is not a release requirement. Never publish a stable build solely because CI passed.
