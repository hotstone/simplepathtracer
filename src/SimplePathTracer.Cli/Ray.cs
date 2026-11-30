namespace SimplePathTracer.Core;

public readonly record struct Ray(Vector4 Origin, Vector4 Dir)
{
    public Vector4 PositionAt(float t) => Origin + (Dir * t);
}
