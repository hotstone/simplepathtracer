namespace SimplePathTracer.Core;

public class Scene
{
    public List<IGeometry> Geometries { get; init; } = new();
    public required Camera Camera { get; init; }

    public Intersection? GetHit(Ray ray, Span<Intersection> hits)
    {
        var hitCount = 0;
        foreach (var geometry in Geometries)
        {
            hitCount += geometry.Intersect(ray, hits[hitCount..]);
        }

        Intersection? nearestHit = null;
        for (var i = 0; i < hitCount; i++)
        {
            if (hits[i].T >= 0.001 && (nearestHit is null || hits[i].T < nearestHit.Value.T))
                nearestHit = hits[i];
        }

        return nearestHit;
    }

    public int CalculateMaxHitsPerRay() => Geometries.Sum(g => g.MaxHitsPerRay);
}
