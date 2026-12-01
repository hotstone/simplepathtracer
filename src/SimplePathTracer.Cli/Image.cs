using ImageMagick;

namespace SimplePathTracer.Core;

public class Image
{
    public int Width { get; init; }
    public int Height { get; init; }
    public Colour[] Data { get; init; }

    public Image(int width, int height)
    {
        Width = width;
        Height = height;
        Data = new Colour[width * height];
    }

    public Colour this[int x, int y]
    {
        get => Data[y * Width + x];
        set { Data[y * Width + x] = value; }
    }

    public void SaveAsBitmap(string path) => Save(path, MagickFormat.Bmp);

    public void SaveAsPng(string path) => Save(path, MagickFormat.Png);

    private void Save(string path, MagickFormat format)
    {
        var settings = new MagickReadSettings
        {
            Width = (uint)Width,
            Height = (uint)Height,
            Format = MagickFormat.Rgb,
            Depth = 8,
        };

        using var magickImage = new MagickImage(ToRgbBytes(), settings);
        magickImage.Write(path, format);
    }

    // 8 bits per channel, row by row from the top; components are clamped to [0, 1].
    private byte[] ToRgbBytes()
    {
        var bytes = new byte[Data.Length * 3];
        for (var i = 0; i < Data.Length; i++)
        {
            var colour = Data[i];
            bytes[i * 3] = ToByteWithGamma(colour.R);
            bytes[i * 3 + 1] = ToByteWithGamma(colour.G);
            bytes[i * 3 + 2] = ToByteWithGamma(colour.B);
        }
        return bytes;
    }

    private static byte ToByte(float component) =>
        (byte)MathF.Round(Math.Clamp(component, 0f, 1f) * 255f);

    private static byte ToByteWithGamma(float component)
    {
        var c = Math.Clamp(component, 0f, 1f);
        var srgb = c <= 0.0031308f ? 12.92f * c : 1.055f * MathF.Pow(c, 1f / 2.4f) - 0.055f;
        return (byte)MathF.Round(srgb * 255f);
    }
}
