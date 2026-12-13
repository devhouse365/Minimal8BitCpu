using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Minimal8BitCpu.Core;

namespace Minimal8BitCpu;

public partial class MainWindow : Window
{
    private readonly Simulator _simulator = new();
    private readonly ObservableCollection<RomRow> _romRows = [];

    public MainWindow()
    {
        InitializeComponent();
        RomGrid.ItemsSource = _romRows;

        SourceEditor.Text = ExampleProgram;
        _simulator.Cpu.StateChanged += RefreshUi;
        RefreshUi();
    }

    private void Assemble_Click(object sender, RoutedEventArgs e)
    {
        var result = _simulator.Assemble(SourceEditor.Text);

        Messages.Text = result.Success
            ? $"Assembly successful. ROM image contains {result.Instructions.Count} instruction(s)."
            : string.Join(Environment.NewLine, result.Errors);

        if (result.Success)
        {
            BuildRomGrid(result.Rom);
            StatusText.Text = "Assembled / Reset";
        }

        RefreshUi();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _simulator.Reset();
        StatusText.Text = "Reset";
        Messages.Text = "CPU reset. ROM restored from assembled image.";
        RefreshUi();
    }

    private void Run_Click(object sender, RoutedEventArgs e)
    {
        if (_simulator.LoadedImage is null)
        {
            Messages.Text = "Assemble a program before running.";
            return;
        }

        _simulator.Run();
        StatusText.Text = "Running";
    }

    private void Pause_Click(object sender, RoutedEventArgs e)
    {
        _simulator.Pause();
        StatusText.Text = "Paused";
    }

    private void Step_Click(object sender, RoutedEventArgs e)
    {
        if (_simulator.LoadedImage is null)
        {
            Messages.Text = "Assemble a program before stepping.";
            return;
        }

        _simulator.Step();
        StatusText.Text = _simulator.Cpu.Halted ? "Halted" : "Single Step";
        RefreshUi();
    }

    private void BuildRomGrid(byte[] rom)
    {
        _romRows.Clear();

        foreach (var instruction in _simulator.Instructions)
        {
            for (var i = 0; i < instruction.Size; i++)
            {
                var address = instruction.Address + i;
                var b = rom[address];

                _romRows.Add(new RomRow
                {
                    Address = address.ToString("X2"),
                    Hex = b.ToString("X2"),
                    Binary = Convert.ToString(b, 2).PadLeft(8, '0'),
                    Instruction = i == 0 ? instruction.Text : FormatOperandByte(instruction, i)
                });
            }
        }
    }

    private static string FormatOperandByte(Models.DecodedInstruction instruction, int index)
    {
        if (instruction.Text.StartsWith("LDI", StringComparison.OrdinalIgnoreCase) && index == 1)
            return instruction.Bytes[index].ToString("X2");

        if (instruction.Text.StartsWith("STA", StringComparison.OrdinalIgnoreCase) && index == 1)
            return "$" + instruction.Bytes[index].ToString("X2");

        return string.Empty;
    }

    private void RefreshUi()
    {
        var a = _simulator.Cpu.A;
        var pc = _simulator.Cpu.PC;

        AccumulatorBits.Text = Bits(a);
        AccumulatorValues.Text =
            $"HEX: {a:X2}    DEC: {a}    ASCII: {Printable(a)}";

        PcBits.Text = Bits(pc);
        PcValues.Text = $"HEX: {pc:X2}    DEC: {pc}";

        CpuState.Text = _simulator.Cpu.Error is not null
            ? "ERROR: " + _simulator.Cpu.Error
            : _simulator.Cpu.Halted ? "HALTED" : "RUNNING / READY";

        CurrentInstruction.Text = _simulator.Cpu.CurrentInstructionAddress >= 0
            ? $"${_simulator.Cpu.CurrentInstructionAddress:X2}"
            : "—";

        LcdLine1.Text = _simulator.Lcd.GetLine(0);
        LcdLine2.Text = _simulator.Lcd.GetLine(1);

        HighlightCurrentInstruction();
    }

    private void HighlightCurrentInstruction()
    {
        if (_simulator.Cpu.CurrentInstructionAddress < 0)
        {
            RomGrid.SelectedIndex = -1;
            return;
        }

        var row = _romRows.FirstOrDefault(
            r => r.Address == _simulator.Cpu.CurrentInstructionAddress.ToString("X2"));

        if (row is not null)
        {
            RomGrid.SelectedItem = row;
            RomGrid.ScrollIntoView(row);
        }
    }

    private static string Bits(byte value)
    {
        var bits = Convert.ToString(value, 2).PadLeft(8, '0');
        return string.Join(" ", bits.Select(c => $"[{c}]"));
    }

    private static string Printable(byte value)
        => value is >= 32 and <= 126 ? $"'{(char)value}'" : "—";

    private const string ExampleProgram = """
; Minimal 8-bit CPU - Hello World
; $F0 is the memory-mapped LCD data address

LDI A, 'H'
STA $F0

LDI A, 'e'
STA $F0

LDI A, 'l'
STA $F0

LDI A, 'l'
STA $F0

LDI A, 'o'
STA $F0

LDI A, ' '
STA $F0

LDI A, 'W'
STA $F0

LDI A, 'o'
STA $F0

LDI A, 'r'
STA $F0

LDI A, 'l'
STA $F0

LDI A, 'd'
STA $F0

HLT
""";
}

public sealed class RomRow
{
    public string Address { get; init; } = "";
    public string Hex { get; init; } = "";
    public string Binary { get; init; } = "";
    public string Instruction { get; init; } = "";
}
