using System.Text;

namespace Minimal8BitCpu.Devices;

public sealed class LcdDevice
{
    public const int DataAddress = 0xF0;
    public const int Columns = 16;
    public const int Rows = 2;

    private readonly char[] _cells = new char[Columns * Rows];

    public int Cursor { get; private set; }

    public LcdDevice() => Reset();

    public void Reset()
    {
        Array.Fill(_cells, ' ');
        Cursor = 0;
    }

    public void Write(byte value)
    {
        switch (value)
        {
            case 0x0D:
                Cursor -= Cursor % Columns;
                break;

            case 0x0A:
                Cursor = Math.Min(((Cursor / Columns) + 1) * Columns, _cells.Length);
                break;

            default:
                if (Cursor < _cells.Length)
                {
                    _cells[Cursor] = value is >= 32 and <= 126 ? (char)value : ' ';
                    Cursor++;
                }
                break;
        }

        if (Cursor >= _cells.Length)
            Cursor = _cells.Length;
    }

    public string GetLine(int row)
    {
        if (row is < 0 or >= Rows)
            throw new ArgumentOutOfRangeException(nameof(row));

        return new string(_cells, row * Columns, Columns);
    }

    public string GetText() => $"{GetLine(0)}\n{GetLine(1)}";
}
