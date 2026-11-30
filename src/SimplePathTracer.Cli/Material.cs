namespace SimplePathTracer.Core;

public class Material
{
    public IBrdf Brdf { get; set; } = new ConstantBrdf(Colour.Black);
    public Colour EmitColour { get; set; } = Colour.Black;
}
