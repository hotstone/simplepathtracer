namespace SimplePathTracer.Core;

public interface IGeometry
{
    Material Material { get; init; }

    /// Store all hits with the geometry in the provided span, and return the number of hits stored
    int Intersect(Ray localRay, Span<Intersection> hits);

    Vector4 NormalAt(Vector4 point);
}
