using System.Diagnostics;
using SimplePathTracer.Core;
using SimplePathTracer.Core.Scenes;

var width = 1000;
var height = 1000;
var outputDirectory = "outputimages";

var sw = Stopwatch.StartNew();

// Generate the scene
Console.WriteLine("Generating scene...");
var scene = SpheresOnPlaneSceneGenerator.Generate(width, height);
var samplesPerPixel = 5;
Console.WriteLine($"Generated scene in {sw.ElapsedMilliseconds}ms");

// Render the image
Console.WriteLine("Rendering...");
sw.Restart();
var tracer = new PathTracer();
var resultImage = tracer.Render(scene, width, height, samplesPerPixel);
Console.WriteLine($"Rendered in {sw.ElapsedMilliseconds}ms");

// Save as a PNG
Directory.CreateDirectory(outputDirectory);
resultImage.SaveAsPng(Path.Combine(outputDirectory, "render.png"));
Console.WriteLine($"Saved image to {Path.GetFullPath(outputDirectory)}");
