namespace SimplePathTracer.Core;

public static class RandomHelper
{
    public static Vector4 RandomUnitVector(Random random)
    {
        var z = 1 - 2 * random.NextSingle();
        var r = MathF.Sqrt(MathF.Max(0, 1 - z * z));
        var phi = 2 * MathF.PI * random.NextSingle();

        return new(r * MathF.Cos(phi), r * MathF.Sin(phi), z, 0f);
    }

    public static Vector4 RandomVectorInHemisphere(Vector4 normal, Random random)
    {
        var vec = RandomUnitVector(random);
        return Vector4.Dot(vec, normal) >= 0f ? vec : -vec;
    }
}
