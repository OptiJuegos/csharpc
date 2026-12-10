// BitConverter.ToHalf(byte[], int): all binary16 bit patterns, byte offsets and the argument checks inherited from ToInt16.
using System;

static string Error(Func<Half> action)
{
    try { action(); return "none"; }
    catch (Exception e) { return e.GetType().Name + ":" + (e is ArgumentException a ? a.ParamName : "-"); }
}

byte[] bytes = new byte[4];
int mismatches = 0;
for (int bits = 0; bits <= ushort.MaxValue; bits++)
{
    bytes[1] = (byte)bits;
    bytes[2] = (byte)(bits >> 8);
    if (BitConverter.HalfToUInt16Bits(BitConverter.ToHalf(bytes, 1)) != (ushort)bits) mismatches++;
}

Console.WriteLine("binary16 mismatches " + mismatches);
Console.WriteLine("offset " + BitConverter.HalfToUInt16Bits(BitConverter.ToHalf(new byte[] { 0xCC, 0x01, 0x7E, 0xDD }, 1)).ToString("X4"));
Console.WriteLine("null " + Error(() => BitConverter.ToHalf(null!, 0)));
Console.WriteLine("negative " + Error(() => BitConverter.ToHalf(new byte[] { 1, 2 }, -1)));
Console.WriteLine("equal length " + Error(() => BitConverter.ToHalf(new byte[] { 1, 2 }, 2)));
Console.WriteLine("empty " + Error(() => BitConverter.ToHalf(Array.Empty<byte>(), 0)));
Console.WriteLine("short at zero " + Error(() => BitConverter.ToHalf(new byte[] { 1 }, 0)));
Console.WriteLine("last byte " + Error(() => BitConverter.ToHalf(new byte[] { 1, 2 }, 1)));
Console.WriteLine("int min " + Error(() => BitConverter.ToHalf(new byte[] { 1, 2 }, int.MinValue)));
Console.WriteLine("int max " + Error(() => BitConverter.ToHalf(new byte[] { 1, 2 }, int.MaxValue)));
