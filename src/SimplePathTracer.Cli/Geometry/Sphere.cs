namespace SimplePathTracer.Core.Geometry;

public class Sphere : GeometryBase
{
    public Sphere(Matrix4x4 transform)
    {
        Transform = transform;
    }

    protected override int LocalIntersect(Ray localRay, Span<Intersection> hits)
    {
        var sphereToRay = localRay.Origin - new Vector4(0f, 0f, 0f, 1f);

        var a = Vector4.Dot(localRay.Dir, localRay.Dir);
        var b = 2f * Vector4.Dot(localRay.Dir, sphereToRay);
        var c = Vector4.Dot(sphereToRay, sphereToRay) - 1f;

        var discriminant = (b * b) - (4f * a * c);
        if (discriminant < 0f)
        {
            return 0;
        }

        var sqrt = MathF.Sqrt(discriminant);

        var inv = 1f / (2f * a);
        hits[0] = new Intersection((-b - sqrt) * inv, this);
        hits[1] = new Intersection((-b + sqrt) * inv, this);
        return 2;
    }

    protected override Vector4 LocalNormalAt(Vector4 localPoint)
    {
        return localPoint - new Vector4(0f, 0f, 0f, 1f);
    }
}
