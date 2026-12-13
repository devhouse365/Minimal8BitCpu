namespace Minimal8BitCpu.Core;

public sealed class Rom
{
    public const int Size = 256;
    private readonly byte[] _image = new byte[Size];

    public byte this[int address]
    {
        get => _image[Validate(address)];
        set => throw new InvalidOperationException("ROM is read-only.");
    }

    public byte Read(int address) => _image[Validate(address)];

    public void Load(byte[] image)
    {
        if (image.Length != Size)
            throw new ArgumentException($"ROM image must contain exactly {Size} bytes.", nameof(image));

        Array.Copy(image, _image, Size);
    }

    public byte[] Snapshot() => (byte[])_image.Clone();

    private static int Validate(int address)
    {
        if (address is < 0 or >= Size)
            throw new ArgumentOutOfRangeException(nameof(address));
        return address;
    }
}
