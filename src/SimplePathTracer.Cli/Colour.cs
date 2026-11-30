namespace SimplePathTracer.Core;

public record struct Colour(float R, float G, float B)
{
    public static Colour Black = new Colour(0f, 0f, 0f);
    public static Colour White = new Colour(1f, 1f, 1f);

    public static Colour operator +(Colour c1, Colour c2) =>
        new Colour(c1.R + c2.R, c1.G + c2.G, c1.B + c2.B);

    public static Colour operator -(Colour c1, Colour c2) =>
        new Colour(c1.R - c2.R, c1.G - c2.G, c1.B - c2.B);

    public static Colour operator *(Colour c1, Colour c2) =>
        new Colour(c1.R * c2.R, c1.G * c2.G, c1.B * c2.B);

    public static Colour operator /(Colour c1, Colour c2) =>
        new Colour(c1.R / c2.R, c1.G / c2.G, c1.B / c2.B);

    public static Colour operator *(Colour c1, float scalar) =>
        new Colour(c1.R * scalar, c1.G * scalar, c1.B * scalar);

    public static Colour operator /(Colour c1, float scalar) =>
        new Colour(c1.R / scalar, c1.G / scalar, c1.B / scalar);
}
