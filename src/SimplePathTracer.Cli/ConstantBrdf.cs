namespace SimplePathTracer.Core;

public class ConstantBrdf(Colour colour) : IBrdf
{
    public Colour Evaluate(Vector4 wi, Vector4 wo, Vector4 normal) => colour;

    public BrdfSample ImportanceSample(Vector4 wo, Vector4 normal, Random random)
    {
        throw new NotImplementedException();
    }
}
