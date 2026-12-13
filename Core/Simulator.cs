using System.Windows.Threading;
using Minimal8BitCpu.Devices;

namespace Minimal8BitCpu.Core;

public sealed class Simulator
{
    public Rom Rom { get; } = new();
    public LcdDevice Lcd { get; } = new();
    public AddressBus Bus { get; }
    public Cpu Cpu { get; }
    public Assembler Assembler { get; } = new();

    private readonly DispatcherTimer _timer;

    public byte[]? LoadedImage { get; private set; }
    public List<Models.DecodedInstruction> Instructions { get; private set; } = [];

    public Simulator()
    {
        Bus = new AddressBus(Rom, Lcd);
        Cpu = new Cpu(Rom, Bus);

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _timer.Tick += (_, _) =>
        {
            Cpu.Step();
            if (Cpu.Halted)
                Pause();
        };
    }

    public AssemblyResult Assemble(string source)
    {
        var result = Assembler.Assemble(source);
        if (!result.Success)
            return result;

        LoadedImage = result.Rom;
        Instructions = result.Instructions;
        Rom.Load(result.Rom);
        Cpu.Reset();
        Lcd.Reset();
        return result;
    }

    public void Reset()
    {
        if (LoadedImage is not null)
            Rom.Load(LoadedImage);

        Cpu.Reset();
        Lcd.Reset();
    }

    public void Step() => Cpu.Step();

    public void Run() => _timer.Start();

    public void Pause() => _timer.Stop();
}
