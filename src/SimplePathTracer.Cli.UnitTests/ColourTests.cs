using SimplePathTracer.Core;

namespace SimplePathTracer.Cli.UnitTests;

[TestFixture]
public class ColourTests
{
    private const float Tolerance = 1e-6f;

    private static void AssertColour(Colour actual, float r, float g, float b)
    {
        Assert.Multiple(() =>
        {
            Assert.That(actual.R, Is.EqualTo(r).Within(Tolerance), "R");
            Assert.That(actual.G, Is.EqualTo(g).Within(Tolerance), "G");
            Assert.That(actual.B, Is.EqualTo(b).Within(Tolerance), "B");
        });
    }

    [Test]
    public void Constructor_SetsComponents()
    {
        var colour = new Colour(0.1f, 0.2f, 0.3f);

        AssertColour(colour, 0.1f, 0.2f, 0.3f);
    }

    [Test]
    public void Components_CanBeSet()
    {
        var colour = new Colour(0f, 0f, 0f);

        colour.R = 0.4f;
        colour.G = 0.5f;
        colour.B = 0.6f;

        AssertColour(colour, 0.4f, 0.5f, 0.6f);
    }

    [Test]
    public void Add_AddsComponentwise()
    {
        var result = new Colour(0.1f, 0.2f, 0.3f) + new Colour(0.5f, 0.25f, 0.125f);

        AssertColour(result, 0.6f, 0.45f, 0.425f);
    }

    [Test]
    public void Subtract_SubtractsComponentwise()
    {
        var result = new Colour(0.9f, 0.8f, 0.7f) - new Colour(0.1f, 0.3f, 0.5f);

        AssertColour(result, 0.8f, 0.5f, 0.2f);
    }

    [Test]
    public void Subtract_CanProduceNegativeComponents()
    {
        var result = new Colour(0.1f, 0.2f, 0.3f) - new Colour(0.5f, 0.5f, 0.5f);

        AssertColour(result, -0.4f, -0.3f, -0.2f);
    }

    [Test]
    public void MultiplyByColour_MultipliesComponentwise()
    {
        var result = new Colour(0.5f, 0.25f, 2f) * new Colour(0.5f, 4f, 0.125f);

        AssertColour(result, 0.25f, 1f, 0.25f);
    }

    [Test]
    public void MultiplyByColour_ByBlack_GivesBlack()
    {
        var result = new Colour(0.3f, 0.6f, 0.9f) * new Colour(0f, 0f, 0f);

        AssertColour(result, 0f, 0f, 0f);
    }

    [Test]
    public void MultiplyByColour_ByWhite_GivesSameColour()
    {
        var result = new Colour(0.3f, 0.6f, 0.9f) * new Colour(1f, 1f, 1f);

        AssertColour(result, 0.3f, 0.6f, 0.9f);
    }

    [Test]
    public void MultiplyByScalar_ScalesEachComponent()
    {
        var result = new Colour(0.1f, 0.2f, 0.3f) * 3f;

        AssertColour(result, 0.3f, 0.6f, 0.9f);
    }

    [Test]
    public void MultiplyByScalar_ByZero_GivesBlack()
    {
        var result = new Colour(0.1f, 0.2f, 0.3f) * 0f;

        AssertColour(result, 0f, 0f, 0f);
    }

    [Test]
    public void Operators_DoNotModifyOperands()
    {
        var a = new Colour(0.2f, 0.4f, 0.6f);
        var b = new Colour(0.5f, 2f, 4f);

        _ = a + b;
        _ = a - b;
        _ = a * b;
        _ = a * 2f;

        AssertColour(a, 0.2f, 0.4f, 0.6f);
        AssertColour(b, 0.5f, 2f, 4f);
    }
}
