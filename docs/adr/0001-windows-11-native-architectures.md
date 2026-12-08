# Retain WinForms and use .NET Framework 4.8.1 for native Windows architectures

The fork targets Windows 11 on x64 and ARM64 while preserving the original audio and scrolling behavior. We retain WinForms and move to .NET Framework 4.8.1 with AnyCPU and 32-bit preference disabled: the bundled audio and input libraries are managed IL, so a migration to modern .NET is not necessary to pursue native ARM64 execution. Pointer-sized interop must be audited and the packaged executable must demonstrate native execution and working audio/input on both architectures before stable publication; an AnyCPU build alone is insufficient evidence.

This intentionally drops older Windows from the supported baseline. A future move to modern .NET should be driven by maintenance or functional needs rather than assumed necessary for ARM support.

Reference: https://learn.microsoft.com/en-us/windows/arm/add-arm-support
