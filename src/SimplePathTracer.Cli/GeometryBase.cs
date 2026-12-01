namespace SimplePathTracer.Core;

public abstract class GeometryBase : IGeometry
{
    public required Material Material { get; init; }
    private Matrix4x4 _inverse = Matrix4x4.Identity;
    private Matrix4x4 _transform = Matrix4x4.Identity;

    public Matrix4x4 Transform
    {
        get => _transform;
        set
        {
            Guard.IsTrue(
                Matrix4x4.Invert(value, out var inverse),
                nameof(value),
                "Geometry transform must be invertible."
            );

            _transform = value;
            _inverse = inverse;
        }
    }

    public int Intersect(Ray ray, Span<Intersection> hits)
    {
        var localRay = new Ray(
            Vector4.Transform(ray.Origin, _inverse),
            Vector4.Transform(ray.Dir, _inverse)
        );
        return LocalIntersect(localRay, hits);
    }

    public Vector4 NormalAt(Vector4 point)
    {
        var localPoint = Vector4.Transform(point, _inverse);
        return LocalNormalAt(localPoint);
    }

    protected abstract int LocalIntersect(Ray localRay, Span<Intersection> hits);
    protected abstract Vector4 LocalNormalAt(Vector4 point);
    public abstract int MaxHitsPerRay { get; }
}
