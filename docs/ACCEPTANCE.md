# 4.2.0 candidate acceptance

Stable publication is pending user results on an Intel Windows 11 PC and Windows 11 ARM in Parallels on an Apple Silicon Mac. Record candidate tag, commit, ZIP SHA-256, Windows version, and results below. A VM validates the guest environment; it does not establish coverage of all ARM hardware or audio drivers.

## Verify the downloaded executable

Extract the entire ZIP into a new writable folder. Run in PowerShell from that folder:

```powershell
Start-Process .\tb-vol-scroll-2.exe -ArgumentList '--diagnostics', 'runtime.txt' -Wait
Get-Content .\runtime.txt
```

On Intel, expect `Process architecture: x64`; on Windows ARM, expect `Process architecture: ARM64`. Both must say `Native execution: True` and `64-bit process: True`. Save the output with your results. Run the ordinary app afterward. Do not run the original and fork together because both would handle the same scroll event.

## On both machines

- Start from the extracted folder with no installed development tools. Confirm startup, tray menu, and clean exit.
- Confirm the settings path in diagnostics belongs to tb-vol-scroll-2. Existing original-app preferences must remain untouched; the fork begins with defaults.
- Scroll over the taskbar to change volume. Enable and check Ctrl mute/unmute, Alt precise mode, and Shift device switching (including first/last device and a single-device list). Check the normal step, precise threshold, inverted scrolling, and hidden-taskbar option.
- Test playback-device list/default selection, volume slider/meter, Windows mixer, trayless launch, normal restart, and administrator restart.
- Test status-bar/tray appearance, font and color selection, primary and secondary taskbars where available, and pointer positioning.
- Apply each of the six languages. Check tray menu, configuration, font picker, playback-device list, volume popup, and update dialog. Confirm no unexpected English application text, missing glyphs, overlaps, or clipped labels at 100%, 150%, and 200% display scaling; restart as needed after changing system scaling.
- For every language, restart to verify persistence. Change language without Apply and close: the saved choice must remain. Restore defaults then Apply: English and other defaults must be saved.
- While still a candidate, update check should report no stable release if the repository has none. Check offline behavior and the release-page link. The app must remain usable; it must not download/replace an EXE or create an updater batch file.
- For a future stable release, verify a higher stable version is offered, equal/older versions are not offered, and all links stay within this fork’s releases. Parser edge cases run in automated checks.

## Results

| Environment | Candidate / commit / ZIP SHA-256 | Windows version | Native process | Functional and language checks | Tester / date |
| --- | --- | --- | --- | --- | --- |
| Intel PC | Pending | Pending | Pending | Pending | Pending |
| Parallels Windows ARM | Pending | Pending | Pending | Pending | Pending |

Resolve failures and repeat affected checks on a new candidate. Publish 4.2.0 stable only after both rows pass, promoting the exact tested ZIP without rebuilding.
