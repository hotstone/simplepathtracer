namespace SimplePathTracer.Core;

public class PathTracer
{
    private int _recursionCount = 0;

    public Image Render(Scene scene, int width, int height, int samplesPerPixel)
    {
        var image = new Image(width, height);

        var maxHitsPerRay = scene.CalculateMaxHitsPerRay();
        var hits = new Intersection[maxHitsPerRay];
        var random = new Random();

        for (var sampleNumber = 1; sampleNumber <= samplesPerPixel; sampleNumber++)
        {
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    _recursionCount = 0;
                    var ray = scene.Camera.RayForPixel(x, y, 0.5f, 0.5f);
                    var sample = TraceRay(scene, ray, hits, random);
                    image[x, y] += (sample - image[x, y]) / sampleNumber;
                }
            }
        }

        return image;
    }

    private Colour TraceRay(Scene scene, Ray ray, Span<Intersection> hits, Random random)
    {
        if (_recursionCount >= 3)
            return Colour.Black;

        if (scene.GetHit(ray, hits) is not { } hit)
        {
            _recursionCount--;
            return Colour.Black;
        }

        // Get details of intersection
        var point = ray.PositionAt(hit.T);
        var normal = hit.Object.NormalAt(point);
        var wo = -ray.Dir;
        var material = hit.Object.Material;
        var brdf = material.Brdf;

        // Randomly sample the hemisphere over intersection point
        var wi = RandomHelper.RandomVectorInHemisphere(normal, random);
        var inversePdf = 2 * MathF.PI;
        var incomingRay = new Ray { Origin = point, Dir = wi };

        // Trace ray through point in hemisphere and evaluate against object's material
        _recursionCount++;
        var incomingCol = TraceRay(scene, incomingRay, hits, random);
        _recursionCount--;
        var col = brdf.Evaluate(wi, wo, normal) * incomingCol * inversePdf + material.EmitColour;

        return col;
    }
}
