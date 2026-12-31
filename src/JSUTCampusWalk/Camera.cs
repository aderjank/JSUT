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

    private Vector3 FlatFront
    {
        get
        {
            var value = new Vector3(Front.X, 0f, Front.Z);
            return value.LengthSquared > 1e-8f ? Vector3.Normalize(value) : -Vector3.UnitZ;
        }
    }

    private Vector3 Right => Vector3.Normalize(Vector3.Cross(FlatFront, Vector3.UnitY));

    public Matrix4 GetViewMatrix() => Matrix4.LookAt(Position, Position + Front, Up);

    public void Move(KeyboardState keyboard, float deltaTime)
    {
        // Clamp unusually large frame deltas after window dragging or debugger pauses.
        var dt = Math.Clamp(deltaTime, 0f, 0.05f);
        var speed = keyboard.IsKeyDown(Keys.LeftShift) ? 12f : 5f;
        var input = Vector3.Zero;

        if (keyboard.IsKeyDown(Keys.W)) input += FlatFront;
        if (keyboard.IsKeyDown(Keys.S)) input -= FlatFront;
        if (keyboard.IsKeyDown(Keys.D)) input += Right;
        if (keyboard.IsKeyDown(Keys.A)) input -= Right;

        // Normalize the combined horizontal input to prevent faster diagonal movement.
        if (input.LengthSquared > 1f)
            input = Vector3.Normalize(input);

        Position += input * speed * dt;

        // Vertical movement is retained as a developer/free-camera control.
        if (keyboard.IsKeyDown(Keys.Space)) Position += Vector3.UnitY * speed * dt;
        if (keyboard.IsKeyDown(Keys.LeftControl)) Position -= Vector3.UnitY * speed * dt;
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
