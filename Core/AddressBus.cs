using Minimal8BitCpu.Devices;

namespace Minimal8BitCpu.Core;

public sealed class AddressBus(Rom rom, LcdDevice lcd)
{
    public byte Read(int address)
    {
        Validate(address);

        if (address == LcdDevice.DataAddress)
            return 0;

        return rom.Read(address);
    }

    public void Write(int address, byte value)
    {
        Validate(address);

        if (address == LcdDevice.DataAddress)
        {
            lcd.Write(value);
            return;
        }

        throw new InvalidOperationException(
            $"Attempted to write ${value:X2} to ROM address ${address:X2}.");
    }

    private static void Validate(int address)
    {
        if (address is < 0 or > 0xFF)
            throw new ArgumentOutOfRangeException(nameof(address));
    }
}
