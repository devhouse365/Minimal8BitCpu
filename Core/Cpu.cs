using Minimal8BitCpu.Devices;
using Minimal8BitCpu.Models;

namespace Minimal8BitCpu.Core;

public sealed class Cpu(Rom rom, AddressBus bus)
{
    public byte A { get; private set; }
    public byte PC { get; private set; }
    public bool Halted { get; private set; }
    public string? Error { get; private set; }
    public int CurrentInstructionAddress { get; private set; } = -1;

    public event Action? StateChanged;

    public void Reset()
    {
        A = 0;
        PC = 0;
        Halted = false;
        Error = null;
        CurrentInstructionAddress = -1;
        StateChanged?.Invoke();
    }

    public void Step()
    {
        if (Halted)
            return;

        try
        {
            CurrentInstructionAddress = PC;
            var opcode = rom.Read(PC);

            switch ((OpCode)opcode)
            {
                case OpCode.Ldi:
                    A = rom.Read((PC + 1) & 0xFF);
                    PC = (byte)(PC + 2);
                    break;

                case OpCode.Sta:
                    var address = rom.Read((PC + 1) & 0xFF);
                    bus.Write(address, A);
                    PC = (byte)(PC + 2);
                    break;

                case OpCode.Hlt:
                    Halted = true;
                    PC = (byte)(PC + 1);
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unknown opcode ${opcode:X2} at address ${CurrentInstructionAddress:X2}.");
            }
        }
        catch (Exception ex)
        {
            Error = ex.Message;
            Halted = true;
        }

        StateChanged?.Invoke();
    }
}
