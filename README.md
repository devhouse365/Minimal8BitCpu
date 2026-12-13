# Minimal 8-Bit CPU Teaching Simulator

A deliberately small C# WPF desktop application implementing the Version 1 teaching CPU specification.

## Requirements

- Windows
- .NET 8 SDK

## Build

From this directory:

```powershell
dotnet restore
dotnet build
dotnet run
```

Or open `Minimal8BitCpu.csproj` in Visual Studio 2022.

## Version 1 architecture

- 8-bit accumulator `A`
- 8-bit program counter `PC`
- 256-byte address space
- Simulated read-only ROM
- `$F0` memory-mapped LCD data address
- 2 × 16 character virtual LCD
- `LDI A,value`
- `STA address`
- `HLT`
- Assemble / Reset / Run / Pause / Single Step

## Instruction encoding

```text
01 vv    LDI A,vv
02 aa    STA aa
FF       HLT
```

Example:

```text
01 48
02 F0
FF
```

## Notes

The ROM is intentionally modeled as immutable from the CPU's point of view.
The address bus handles the distinction between ROM and the LCD device.
The CPU contains no LCD-specific code.

This is a teaching simulator, not a historical CPU emulator.
7