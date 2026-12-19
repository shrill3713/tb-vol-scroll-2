# Windows release acceptance

Confirmed support is for Intel/AMD PCs (x86-based) running 64-bit Windows 11. Record candidate tag, commit, ZIP SHA-256, Windows version, and results below for future release validation. ARM is unsupported; optional ARM feedback is welcome through [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues), but ARM testing is not a release requirement.

## Verify the downloaded executable

Extract the entire ZIP into a new writable folder. Run in PowerShell from that folder:

```powershell
Start-Process .\tb-vol-scroll-2.exe -ArgumentList '--diagnostics', 'runtime.txt' -Wait
Get-Content .\runtime.txt
```

On supported Intel/AMD PCs, expect `Process architecture: x64`. Diagnostics must also say `Native execution: True` and `64-bit process: True`. Save the output with your results. Run the ordinary app afterward. Do not run the original and fork together because both would handle the same scroll event.

## On supported Intel/AMD PCs

- Start from the extracted folder with no installed development tools. Confirm startup, tray menu, and clean exit.
- Confirm that the diagnostics report includes only the version, process architecture, native execution status, and bitness. Verify that the fork starts with defaults on a clean profile and that original-app preferences remain untouched.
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
| Intel/AMD PC, 64-bit Windows 11 | Pending | Pending | Pending | Pending | Pending |

Resolve failures and repeat affected checks on a new candidate. Publish a stable release only after the supported-platform checks pass, promoting the exact tested ZIP without rebuilding.

## Unsupported ARM observation

On 9 December 2026, testing in Parallels Desktop 27.1.0 (58756) on Windows ARM found that HDMI TV loudness did not follow the Windows master volume; only mute worked. This also occurred with tb-vol-scroll closed, with Mac volume synchronization disabled, and across Windows Media Player 11.2610.5.0, VLC, and another media player. The player’s own volume control worked. The cursor indicator was subsequently reported to work normally with and without HDMI. This observation does not establish the cause or demonstrate a general problem on physical Windows ARM PCs. ARM may work in some setups, but is not supported.
