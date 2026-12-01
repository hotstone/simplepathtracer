namespace SimplePathTracer.Core;

public class Plane : GeometryBase
{
    public override int MaxHitsPerRay => 1;

    protected override int LocalIntersect(Ray localRay, Span<Intersection> hits)
    {
        if (MathF.Abs(localRay.Dir.Y) < 0.001)
            return 0;

        var t = -localRay.Origin.Y / localRay.Dir.Y;
        hits[0] = new Intersection(t, this);
        return 1;
    }

    protected override Vector4 LocalNormalAt(Vector4 point) => new Vector4(0, 1, 0, 0);
}
