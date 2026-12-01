using SimplePathTracer.Core.Geometry;

namespace SimplePathTracer.Core.Scenes;

public static class BasicSphereSceneGenerator
{
    public static Scene Generate(int width, int height)
    {
        var camera = new Camera(width, height, 2f * MathF.Atan(0.52f));
        camera.LookAt(Vector3.Zero, new Vector3(0, 0, 40));

        //
        // Plane
        //
        var plane = new Plane()
        {
            Transform = Matrix4x4.CreateTranslation(0, -10, 0),
            Material = new Material { Brdf = new LambertianBrdf(new(0.8f, 0.1f, 0.1f)) },
        };

        //
        // Sphere
        //
        var sphere = new Sphere()
        {
            Transform = Matrix4x4.CreateScale(5) * Matrix4x4.CreateTranslation(0, -5, 40),
            Material = new Material { Brdf = new LambertianBrdf(new(1f, 1f, 1f)) },
        };

        //
        // Light source sphere
        //
        var emittingSphere = new Sphere()
        {
            Transform = Matrix4x4.CreateScale(2.5f) * Matrix4x4.CreateTranslation(0, 10, 30),
            Material = new Material { EmitColour = new Colour(2.5f, 2.5f, 2.5f) },
        };

        var scene = new Scene { Geometries = [sphere, emittingSphere, plane], Camera = camera };

        return scene;
    }
}
