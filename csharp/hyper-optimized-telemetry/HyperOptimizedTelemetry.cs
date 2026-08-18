public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        var (type, prefix) = FindType(reading);
        byte[] buffer = [prefix, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00];
        var values = type switch
        {
            Type.Ushort => BitConverter.GetBytes((ushort)reading),
            Type.Short => BitConverter.GetBytes((short)reading),
            Type.Int => BitConverter.GetBytes((int)reading),
            Type.UInt => BitConverter.GetBytes((uint)reading),
            Type.Long => BitConverter.GetBytes(reading),
            _ => throw new NotImplementedException()
        };

        for (var i = 0; i < values.Length; i++)
        {
            buffer[i + 1] = values[i];
        }
        
        return buffer;
    }

    public static long FromBuffer(byte[] buffer)
    {
        var span = buffer.AsSpan()[1..];
        return buffer[0] switch
        {
            0x2 => BitConverter.ToUInt16(span),
            256 - 0x2 => BitConverter.ToInt16(span),
            256 - 0x4 => BitConverter.ToInt32(span),
            0x4 => BitConverter.ToUInt32(span),
            256 - 0x8 => BitConverter.ToInt64(span),
            _ => 0
        };
    }
    
    private enum Type
    {
        Ushort,
        Short,
        Int,
        UInt,
        Long,
    }
    
    private static (Type type, byte prefix) FindType(long reading)
    {
        return reading switch
        {
            >= UInt16.MinValue and <= UInt16.MaxValue  => (Type.Ushort, 0x2), 
            >= Int16.MinValue and <= Int16.MaxValue  => (Type.Short, 256 - 0x2), 
            >= Int32.MinValue and <= Int32.MaxValue  => (Type.Int, 256 - 0x4), 
            >= UInt32.MinValue and <= UInt32.MaxValue  => (Type.UInt, 0x4), 
            _  => (Type.Long, 256 - 0x8)
        };
    }
}
