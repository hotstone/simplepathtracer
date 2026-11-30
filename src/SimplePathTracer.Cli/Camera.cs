namespace SimplePathTracer.Core;

public class Camera
{
    private Matrix4x4 _inverse = Matrix4x4.Identity;
    private Matrix4x4 _transform = Matrix4x4.Identity;

    private int _hSize;
    private int _vSize;
    private float _fieldOfView;
    private float _halfWidth;
    private float _halfHeight;
    private float _pixelSize;

    public Camera(int hSize, int vSize, float fieldOfView)
    {
        _hSize = hSize;
        _vSize = vSize;
        _fieldOfView = fieldOfView;

        var halfView = MathF.Tan(fieldOfView / 2f);
        var aspect = (float)hSize / vSize;
        if (aspect >= 1f)
        {
            _halfWidth = halfView;
            _halfHeight = halfView / aspect;
        }
        else
        {
            _halfWidth = halfView * aspect;
            _halfHeight = halfView;
        }

        _pixelSize = (_halfWidth * 2f) / hSize;
    }

    public Matrix4x4 Transform
    {
        get => _transform;
        set
        {
            Guard.IsTrue(
                Matrix4x4.Invert(value, out var inverse),
                nameof(value),
                "Camera transform must be invertible."
            );

            _transform = value;
            _inverse = inverse;
        }
    }

    public void LookAt(Vector3 from, Vector3 to) => LookAt(from, to, Vector3.UnitY);

    public void LookAt(Vector3 from, Vector3 to, Vector3 up) =>
        Transform = Matrix4x4.CreateLookAt(from, to, up);

    public Ray RayForPixel(int px, int py, float offsetX, float offsetY)
    {
        // Offset from the canvas edge to the sub-pixel sample, then to camera-space coordinates.
        // The camera looks toward -z, so +x is to the left, hence the subtractions.
        var xOffset = (px + offsetX) * _pixelSize;
        var yOffset = (py + offsetY) * _pixelSize;
        var cameraX = _halfWidth - xOffset;
        var cameraY = _halfHeight - yOffset;

        // The canvas is at z = -1 in camera space; map it and the eye into the world.
        var pixel = Vector4.Transform(new Vector4(cameraX, cameraY, -1f, 1f), _inverse);
        var origin = Vector4.Transform(new Vector4(0f, 0f, 0f, 1f), _inverse);
        var direction = Vector4.Normalize(pixel - origin);

        return new Ray(origin, direction);
    }
}
