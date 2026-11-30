using SimplePathTracer.Core;
using SimplePathTracer.Core.Geometry;

var width = 1000;
var height = 1000;
var outputDirectory = "outputimages";

var camera = new Camera(width, height, 2f * MathF.Atan(0.52f));
camera.LookAt(Vector3.Zero, new Vector3(0, 0, 40));

var transform = Matrix4x4.Identity;
transform = transform * Matrix4x4.CreateScale(10);
transform = transform * Matrix4x4.CreateTranslation(0, -10, 40);
var sphere = new Sphere(transform)
{
    Material = new Material { Brdf = new LambertianBrdf(new(1f, 1f, 1f)) },
};

transform = Matrix4x4.Identity;
transform = transform * Matrix4x4.CreateScale(5);
transform = transform * Matrix4x4.CreateTranslation(0, 10, 40);
var emittingSphere = new Sphere(transform)
{
    Material = new Material { EmitColour = new Colour(1.5f, 1.5f, 1.5f) },
};

var scene = new Scene { Spheres = [sphere, emittingSphere], Camera = camera };

var samplesPerPixel = 100;

var tracer = new PathTracer();
var resultImage = tracer.Render(scene, width, height, samplesPerPixel);
Directory.CreateDirectory(outputDirectory);
resultImage.SaveAsPng(Path.Combine(outputDirectory, "render.png"));

Console.WriteLine($"Saved image to {Path.GetFullPath(outputDirectory)}");
