namespace SimplePathTracer.Core;

public interface IBrdf
{
    Colour Evaluate(Vector4 wi, Vector4 wo, Vector4 normal);
    BrdfSample ImportanceSample(Vector4 wo, Vector4 normal, Random random);
}

public record struct BrdfSample(Vector4 Direction, Colour colour, float Pdf, bool isSpecular);
