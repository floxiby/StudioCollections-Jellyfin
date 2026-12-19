namespace StudioCollections;

public static class MediaValidation
{
    public static bool IsSupported(string extension, ReadOnlySpan<byte> header) => extension switch
    {
        ".png" => header.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
        ".jpg" => header.StartsWith(new byte[] { 255, 216, 255 }),
        ".webp" => header.Length >= 12 && header[..4].SequenceEqual("RIFF"u8) && header.Slice(8, 4).SequenceEqual("WEBP"u8),
        ".mp4" => header.Length >= 12 && header.Slice(4, 4).SequenceEqual("ftyp"u8),
        ".webm" => header.StartsWith(new byte[] { 0x1a, 0x45, 0xdf, 0xa3 }),
        _ => false
    };
}
