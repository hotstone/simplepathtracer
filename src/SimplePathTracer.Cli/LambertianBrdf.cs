namespace SimplePathTracer.Core;

public class LambertianBrdf(Colour colour) : IBrdf
{
    public Colour Evaluate(Vector4 wi, Vector4 wo, Vector4 normal)
    {
        if (Vector4.Dot(wi, normal) <= 0 || Vector4.Dot(wo, normal) <= 0f)
            return Colour.Black;

        return colour * (1 / MathF.PI) * Vector4.Dot(normal, wi);
    }

    public BrdfSample ImportanceSample(Vector4 wo, Vector4 normal, Random random)
    {
        var dir = SampleCosWeightedHemisphere(wo, normal, random);
        return new(dir, colour, 1f, false);
    }

    private Vector4 SampleCosWeightedHemisphere(Vector4 wo, Vector4 normal, Random random)
    {
        var u1 = random.NextSingle();
        var u2 = random.NextSingle();

        var r = MathF.Sqrt(u1);
        var theta = 2f * MathF.PI * u2;
        var x = r * MathF.Cos(theta);
        var y = r * MathF.Sin(theta);
        var z = MathF.Sqrt(MathF.Max(0f, 1f - u1)); // x² + y² + z² = u1 + (1 - u1) = 1, so unit.

        var n = new Vector3(normal.X, normal.Y, normal.Z);
        var tangent =
            MathF.Abs(n.X) > 0.9f
                ? Vector3.Normalize(Vector3.Cross(n, Vector3.UnitY))
                : Vector3.Normalize(Vector3.Cross(n, Vector3.UnitX));
        var bitangent = Vector3.Cross(n, tangent);

        var d = (x * tangent) + (y * bitangent) + (z * n);
        return new Vector4(d.X, d.Y, d.Z, 0f);
    }
}
