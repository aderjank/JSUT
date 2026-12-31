using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace JSUTCampusWalk;

internal sealed class Camera
{
    private float _yaw = -90f;
    private float _pitch = -8f;
    private bool _firstMouse = true;

    public Vector3 Position { get; private set; } = new(0f, 2f, 8f);
    public Vector3 Front { get; private set; } = -Vector3.UnitZ;
    public Vector3 Up { get; private set; } = Vector3.UnitY;
    private Vector3 Right => Vector3.Normalize(Vector3.Cross(Front, Vector3.UnitY));

    public Matrix4 GetViewMatrix() => Matrix4.LookAt(Position, Position + Front, Up);

    public void Move(KeyboardState keyboard, float deltaTime)
    {
        var speed = keyboard.IsKeyDown(Keys.LeftShift) ? 12f : 5f;
        var distance = speed * deltaTime;
        var flatFront = new Vector3(Front.X, 0f, Front.Z);
        if (flatFront.LengthSquared > 0.0001f)
            flatFront = Vector3.Normalize(flatFront);

        if (keyboard.IsKeyDown(Keys.W)) Position += flatFront * distance;
        if (keyboard.IsKeyDown(Keys.S)) Position -= flatFront * distance;
        if (keyboard.IsKeyDown(Keys.A)) Position -= Right * distance;
        if (keyboard.IsKeyDown(Keys.D)) Position += Right * distance;
        if (keyboard.IsKeyDown(Keys.Space)) Position += Vector3.UnitY * distance;
        if (keyboard.IsKeyDown(Keys.LeftControl)) Position -= Vector3.UnitY * distance;
    }

    public void Look(Vector2 mouseDelta)
    {
        if (_firstMouse)
        {
            _firstMouse = false;
            return;
        }

        const float sensitivity = 0.12f;
        _yaw += mouseDelta.X * sensitivity;
        _pitch -= mouseDelta.Y * sensitivity;
        _pitch = Math.Clamp(_pitch, -89f, 89f);

        var direction = new Vector3(
            MathF.Cos(MathHelper.DegreesToRadians(_yaw)) * MathF.Cos(MathHelper.DegreesToRadians(_pitch)),
            MathF.Sin(MathHelper.DegreesToRadians(_pitch)),
            MathF.Sin(MathHelper.DegreesToRadians(_yaw)) * MathF.Cos(MathHelper.DegreesToRadians(_pitch)));

        Front = Vector3.Normalize(direction);
    }
}
