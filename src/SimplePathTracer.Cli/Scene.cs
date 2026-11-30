using SimplePathTracer.Core.Geometry;

namespace SimplePathTracer.Core;

public class Scene
{
    public List<Sphere> Spheres { get; init; } = new();
    public required Camera Camera { get; init; }

    public Intersection? GetHit(Ray ray, Span<Intersection> hits)
    {
        var hitCount = 0;
        foreach (var sphere in Spheres)
        {
            hitCount += sphere.Intersect(ray, hits[hitCount..]);
        }

        Intersection? nearestHit = null;
        for (var i = 0; i < hitCount; i++)
        {
            if (hits[i].T >= 0.001 && (nearestHit is null || hits[i].T < nearestHit.Value.T))
                nearestHit = hits[i];
        }

        return nearestHit;
    }
}
