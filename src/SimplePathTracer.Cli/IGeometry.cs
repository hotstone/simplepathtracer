namespace SimplePathTracer.Core;

public interface IGeometry
{
    Material Material { get; init; }

    /// Max possible intersections with a single ray
    int MaxHitsPerRay { get; }

    /// Store all hits with the geometry in the provided span, and return the number of hits stored
    int Intersect(Ray localRay, Span<Intersection> hits);

    /// Get the normal at the given point
    Vector4 NormalAt(Vector4 point);
}
