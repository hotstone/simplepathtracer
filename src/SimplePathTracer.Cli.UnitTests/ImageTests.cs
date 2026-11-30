using ImageMagick;
using SimplePathTracer.Core;

namespace SimplePathTracer.Cli.UnitTests;

[TestFixture]
public class ImageTests
{
    private string _directory = null!;

    [SetUp]
    public void SetUp()
    {
        _directory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(_directory);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_directory, recursive: true);

    // 3x2 image: the top row is red, green, blue; the bottom row is
    // out-of-range high, out-of-range low, and a pixel that was never assigned.
    private static Image CreateImage()
    {
        var image = new Image(3, 2);
        image.Data[0] = new Colour(1f, 0f, 0f);
        image.Data[1] = new Colour(0f, 1f, 0f);
        image.Data[2] = new Colour(0f, 0f, 1f);
        image.Data[3] = new Colour(2f, 5f, 1.5f);
        image.Data[4] = new Colour(-1f, -0.5f, 0.2f);
        return image;
    }

    private static void AssertPixel(MagickImage saved, int x, int y, byte r, byte g, byte b)
    {
        var colour = saved.GetPixels().GetPixel(x, y).ToColor()!;
        Assert.Multiple(() =>
        {
            Assert.That(colour.R, Is.EqualTo(r), $"R at ({x}, {y})");
            Assert.That(colour.G, Is.EqualTo(g), $"G at ({x}, {y})");
            Assert.That(colour.B, Is.EqualTo(b), $"B at ({x}, {y})");
        });
    }

    private static void AssertSavedCorrectly(string path, MagickFormat expectedFormat)
    {
        using var saved = new MagickImage(path);

        Assert.That(saved.Format, Is.EqualTo(expectedFormat));
        Assert.That(saved.Width, Is.EqualTo(3u));
        Assert.That(saved.Height, Is.EqualTo(2u));

        AssertPixel(saved, 0, 0, 255, 0, 0);
        AssertPixel(saved, 1, 0, 0, 255, 0);
        AssertPixel(saved, 2, 0, 0, 0, 255);
        AssertPixel(saved, 0, 1, 255, 255, 255);
        AssertPixel(saved, 1, 1, 0, 0, 51);
        AssertPixel(saved, 2, 1, 0, 0, 0);
    }

    [Test]
    public void SaveAsBitmap_WritesBitmapWithExpectedPixels()
    {
        var path = Path.Combine(_directory, "image.bmp");

        CreateImage().SaveAsBitmap(path);

        AssertSavedCorrectly(path, MagickFormat.Bmp);
    }

    [Test]
    public void SaveAsPng_WritesPngWithExpectedPixels()
    {
        var path = Path.Combine(_directory, "image.png");

        CreateImage().SaveAsPng(path);

        AssertSavedCorrectly(path, MagickFormat.Png);
    }

    [Test]
    public void Save_UsesRequestedFormatRegardlessOfExtension()
    {
        var path = Path.Combine(_directory, "image.dat");

        CreateImage().SaveAsPng(path);

        using var saved = new MagickImage(path);
        Assert.That(saved.Format, Is.EqualTo(MagickFormat.Png));
    }
}
