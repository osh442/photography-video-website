using System.Buffers.Binary;
using PhotoNetwork.Services.Seeding;

namespace PhotoNetwork.Tests;

public class PngImageTests
{
    [Fact]
    public void Create_WritesPngSignatureAndSize()
    {
        var png = PngImage.Create(30, 20, (x, y) => ((byte)x, (byte)y, (byte)0));

        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, png.Take(8));
        Assert.Equal(30u, BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(16, 4)));
        Assert.Equal(20u, BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(20, 4)));
    }
}
