using SimplePathTracer.Core.Geometry;

namespace SimplePathTracer.Core.Scenes;

public static class SpheresOnPlaneSceneGenerator
{
    public static Scene Generate(int width, int height)
    {
        int sphereCount = 1500;
        var random = new Random(13);

        var camera = new Camera(width, height, 2f * MathF.Atan(0.52f));
        camera.LookAt(new Vector3(0, 10, -20), new Vector3(0, -5, 40));

        //
        // Plane
        //
        var plane = new Plane()
        {
            Transform = Matrix4x4.CreateTranslation(0, -10, 0),
            Material = new Material { Brdf = new LambertianBrdf(new(0.8f, 0.8f, 0.8f)) },
        };

        //
        // A random collection of spheres
        //
        var spheres = new List<Sphere>();
        var locations = new List<(Vector3 Origin, float Radius)>();
        for (var i = 0; i < sphereCount; i++)
        {
            var radius = random.NextSingle() * 4f;
            var x = (random.NextSingle() - 0.5f) * 500;
            var y = -10 + radius;
            var z = 20f + (random.NextSingle() - 0.5f) * 500;

            var origin = new Vector3(x, y, z);
            var doesOverlap = locations.Any(s =>
                Vector3.DistanceSquared(s.Origin, origin)
                < (s.Radius + radius) * (s.Radius + radius)
            );

            if (doesOverlap)
            {
                i--;
                continue;
            }

            var sphere = new Sphere()
            {
                Transform = Matrix4x4.CreateScale(radius) * Matrix4x4.CreateTranslation(x, y, z),
                Material = new Material
                {
                    Brdf = new LambertianBrdf(
                        new(random.NextSingle(), random.NextSingle(), random.NextSingle())
                    ),
                },
            };
            spheres.Add(sphere);
            locations.Add(new(new(x, y, z), radius));
        }

        //
        // Light source sphere
        //
        var emittingSphere = new Sphere()
        {
            Transform = Matrix4x4.CreateScale(20f) * Matrix4x4.CreateTranslation(20, 50, 50),
            Material = new Material { EmitColour = new Colour(10f, 10f, 10f) },
        };
        var emittingSphere2 = new Sphere()
        {
            Transform = Matrix4x4.CreateScale(20f) * Matrix4x4.CreateTranslation(-30, 50, 10),
            Material = new Material { EmitColour = new Colour(10f, 10f, 10f) },
        };

        var scene = new Scene
        {
            Geometries = [.. spheres, emittingSphere, emittingSphere2, plane],
            Camera = camera,
        };

        return scene;
    }
}
