namespace Minimal8BitCpu.Models;

public enum OpCode : byte
{
    Ldi = 0x01,
    Sta = 0x02,
    Hlt = 0xFF
}

public sealed record DecodedInstruction(
    int Address,
    int Size,
    byte[] Bytes,
    string Text);
