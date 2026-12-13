using System.Globalization;
using System.Text;
using Minimal8BitCpu.Models;

namespace Minimal8BitCpu.Core;

public sealed class AssemblyResult
{
    //public byte[] Rom { get; init; } = new byte[256];
    public byte[] Rom { get; set; } = new byte[256];
    //public List<DecodedInstruction> Instructions { get; init; } = [];
    public List<DecodedInstruction> Instructions { get; set; } = [];
    public List<string> Errors { get; init; } = [];
    public bool Success => Errors.Count == 0;
}

public sealed class Assembler
{
    public const int RomSize = 256;

    public AssemblyResult Assemble(string source)
    {
        var result = new AssemblyResult();
        var rom = new byte[RomSize];
        var instructions = new List<DecodedInstruction>();
        var address = 0;

        var lines = source.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        for (var lineNumber = 0; lineNumber < lines.Length; lineNumber++)
        {
            var original = lines[lineNumber];
            var line = StripComment(original).Trim();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            try
            {
                var tokens = Tokenize(line);
                if (tokens.Count == 0)
                    continue;

                var mnemonic = tokens[0].ToUpperInvariant();

                switch (mnemonic)
                {
                    case "LDI":
                        if (tokens.Count != 3 || !tokens[1].Equals("A", StringComparison.OrdinalIgnoreCase))
                            throw new AssemblerException("Expected: LDI A, value");

                        EnsureSpace(address, 2);
                        var value = ParseByte(tokens[2]);
                        rom[address] = (byte)OpCode.Ldi;
                        rom[address + 1] = value;
                        instructions.Add(new DecodedInstruction(
                            address, 2, [rom[address], rom[address + 1]],
                            $"LDI A,{FormatOperand(tokens[2], value)}"));
                        address += 2;
                        break;

                    case "STA":
                        if (tokens.Count != 2)
                            throw new AssemblerException("Expected: STA address");

                        EnsureSpace(address, 2);
                        var target = ParseByte(tokens[1]);
                        rom[address] = (byte)OpCode.Sta;
                        rom[address + 1] = target;
                        instructions.Add(new DecodedInstruction(
                            address, 2, [rom[address], rom[address + 1]],
                            $"STA ${target:X2}"));
                        address += 2;
                        break;

                    case "HLT":
                        if (tokens.Count != 1)
                            throw new AssemblerException("HLT takes no operands");

                        EnsureSpace(address, 1);
                        rom[address] = (byte)OpCode.Hlt;
                        instructions.Add(new DecodedInstruction(
                            address, 1, [rom[address]], "HLT"));
                        address++;
                        break;

                    default:
                        throw new AssemblerException($"Unknown instruction '{tokens[0]}'.");
                }
            }
            catch (AssemblerException ex)
            {
                result.Errors.Add($"Line {lineNumber + 1}: {ex.Message}");
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Line {lineNumber + 1}: Invalid syntax ({ex.Message})");
            }
        }

        result.Rom = rom;
        result.Instructions = instructions;
        return result;
    }

    private static string StripComment(string line)
    {
        var inChar = false;
        for (var i = 0; i < line.Length; i++)
        {
            if (line[i] == '\'' && (i == 0 || line[i - 1] != '\\'))
                inChar = !inChar;
            if (line[i] == ';' && !inChar)
                return line[..i];
        }
        return line;
    }

    private static List<string> Tokenize(string line)
    {
        var tokens = new List<string>();
        var current = new StringBuilder();
        var inChar = false;

        foreach (var c in line)
        {
            if (c == '\'')
            {
                inChar = !inChar;
                current.Append(c);
                continue;
            }

            if (!inChar && (char.IsWhiteSpace(c) || c == ','))
            {
                if (current.Length > 0)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                }
            }
            else
            {
                current.Append(c);
            }
        }

        if (current.Length > 0)
            tokens.Add(current.ToString());

        return tokens;
    }

    private static byte ParseByte(string text)
    {
        text = text.Trim();

        if (text.Length >= 2 && text[0] == '\'' && text[^1] == '\'')
        {
            var inner = text[1..^1];
            if (inner.Length != 1)
                throw new AssemblerException("Invalid character literal.");
            return (byte)inner[0];
        }

        if (text.StartsWith("$", StringComparison.Ordinal))
        {
            if (!byte.TryParse(text[1..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hex))
                throw new AssemblerException("Invalid hexadecimal number.");
            return hex;
        }

        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            if (!byte.TryParse(text[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hex))
                throw new AssemblerException("Invalid hexadecimal number.");
            return hex;
        }

        if (!byte.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dec))
            throw new AssemblerException("Invalid number.");

        return dec;
    }

    private static string FormatOperand(string source, byte value)
        => source.StartsWith("'") ? source : value.ToString("X2");

    private static void EnsureSpace(int address, int bytes)
    {
        if (address + bytes > RomSize)
            throw new AssemblerException("ROM/program too large.");
    }

    private sealed class AssemblerException(string message) : Exception(message);
}
