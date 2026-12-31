using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace JSUTCampusWalk;

internal sealed class CampusWalkWindow : GameWindow
{
    private readonly Camera _camera = new();
    private int _vao;
    private int _vbo;
    private int _shader;
    private int _viewLocation;
    private int _projectionLocation;
    private int _modelLocation;
    private int _cameraPositionLocation;
    private int _vertexCount;
    private Matrix4 _sceneModel = Matrix4.Identity;
    private string _sceneStatus = "Built-in test scene";

    public CampusWalkWindow(GameWindowSettings gameSettings, NativeWindowSettings nativeSettings)
        : base(gameSettings, nativeSettings) { }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.52f, 0.72f, 0.88f, 1f);
        GL.Enable(EnableCap.DepthTest);
        GL.Enable(EnableCap.CullFace);
        GL.CullFace(CullFaceMode.Back);
        GL.FrontFace(FrontFaceDirection.Ccw);

        _shader = CreateShaderProgram(VertexShaderSource, FragmentShaderSource);
        _viewLocation = GL.GetUniformLocation(_shader, "uView");
        _projectionLocation = GL.GetUniformLocation(_shader, "uProjection");
        _modelLocation = GL.GetUniformLocation(_shader, "uModel");
        _cameraPositionLocation = GL.GetUniformLocation(_shader, "uCameraPosition");

        var modelPath = FindCampusModel();
        float[] vertices;
        if (modelPath is not null)
        {
            try
            {
                var campus = ObjModel.Load(modelPath);
                vertices = campus.Vertices;
                _sceneModel = campus.GetModelMatrix();
                _sceneStatus = $"Campus OBJ: {Path.GetFileName(modelPath)} ({campus.VertexCount:N0} vertices)";
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Campus model load failed: {ex.Message}");
                vertices = BuildStarterGeometry();
                _sceneStatus = "Model load failed; built-in test scene";
            }
        }
        else
        {
            vertices = BuildStarterGeometry();
            _sceneStatus = "No campus.obj found; built-in test scene";
        }

        _vertexCount = vertices.Length / 9;
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();
        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

        var stride = 9 * sizeof(float);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));
        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(2, 3, VertexAttribPointerType.Float, false, stride, 6 * sizeof(float));
        GL.EnableVertexAttribArray(2);

        CursorState = CursorState.Grabbed;
        Console.WriteLine($"OpenGL: {GL.GetString(StringName.Version)}");
        Console.WriteLine(_sceneStatus);
        Title = $"JSUT Campus Walk - {_sceneStatus}";
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        if (!IsFocused) return;

        if (KeyboardState.IsKeyDown(Keys.Escape))
        {
            Close();
            return;
        }

        _camera.Move(KeyboardState, (float)args.Time);
        _camera.Look(MouseState.Delta);
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.UseProgram(_shader);
        GL.BindVertexArray(_vao);

        var aspect = Size.Y == 0 ? 16f / 9f : (float)Size.X / Size.Y;
        var projection = Matrix4.CreatePerspectiveFieldOfView(
            MathHelper.DegreesToRadians(65f), aspect, 0.1f, 2000f);
        var view = _camera.GetViewMatrix();
        var model = _sceneModel;

        GL.UniformMatrix4(_viewLocation, false, ref view);
        GL.UniformMatrix4(_projectionLocation, false, ref projection);
        GL.UniformMatrix4(_modelLocation, false, ref model);
        GL.Uniform3(_cameraPositionLocation, _camera.Position);
        GL.DrawArrays(PrimitiveType.Triangles, 0, _vertexCount);

        SwapBuffers();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUnload()
    {
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        GL.BindVertexArray(0);
        GL.UseProgram(0);
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        GL.DeleteProgram(_shader);
        base.OnUnload();
    }

    private static string? FindCampusModel()
    {
        var candidates = new[]
        {
            Path.Combine(Environment.CurrentDirectory, "Assets", "Campus", "campus.obj"),
            Path.Combine(AppContext.BaseDirectory, "Assets", "Campus", "campus.obj")
        };
        return candidates.FirstOrDefault(File.Exists);
    }

    private static float[] BuildStarterGeometry()
    {
        var data = new List<float>();
        AddQuad(data,
            new(-50, 0, -50), new(50, 0, -50), new(50, 0, 50), new(-50, 0, 50),
            new(0.22f, 0.34f, 0.22f));

        var a = new Vector3(-1, -1, -1);
        var b = new Vector3( 1, -1, -1);
        var c = new Vector3( 1,  1, -1);
        var d = new Vector3(-1,  1, -1);
        var e = new Vector3(-1, -1,  1);
        var f = new Vector3( 1, -1,  1);
        var g = new Vector3( 1,  1,  1);
        var h = new Vector3(-1,  1,  1);

        AddQuad(data, a, b, c, d, new(0.72f, 0.66f, 0.52f));
        AddQuad(data, f, e, h, g, new(0.72f, 0.66f, 0.52f));
        AddQuad(data, e, a, d, h, new(0.62f, 0.58f, 0.48f));
        AddQuad(data, b, f, g, c, new(0.62f, 0.58f, 0.48f));
        AddQuad(data, d, c, g, h, new(0.82f, 0.78f, 0.68f));
        AddQuad(data, e, f, b, a, new(0.52f, 0.48f, 0.40f));
        return ConvertToLitVertices(data);
    }

    private static float[] ConvertToLitVertices(List<float> flatVertices)
    {
        var result = new List<float>(flatVertices.Count / 6 * 9);
        for (var i = 0; i + 17 < flatVertices.Count; i += 18)
        {
            var a = new Vector3(flatVertices[i], flatVertices[i + 1], flatVertices[i + 2]);
            var b = new Vector3(flatVertices[i + 6], flatVertices[i + 7], flatVertices[i + 8]);
            var c = new Vector3(flatVertices[i + 12], flatVertices[i + 13], flatVertices[i + 14]);
            var cross = Vector3.Cross(b - a, c - a);
            var normal = cross.LengthSquared > 1e-12f ? Vector3.Normalize(cross) : Vector3.UnitY;
            for (var vertex = 0; vertex < 3; vertex++)
            {
                var offset = i + vertex * 6;
                result.Add(flatVertices[offset]);
                result.Add(flatVertices[offset + 1]);
                result.Add(flatVertices[offset + 2]);
                result.Add(normal.X);
                result.Add(normal.Y);
                result.Add(normal.Z);
                result.Add(flatVertices[offset + 3]);
                result.Add(flatVertices[offset + 4]);
                result.Add(flatVertices[offset + 5]);
            }
        }
        return result.ToArray();
    }

    private static void AddQuad(List<float> data, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 color)
    {
        // Reverse winding so the ground faces +Y and box faces point outward.
        AddVertex(data, a, color); AddVertex(data, c, color); AddVertex(data, b, color);
        AddVertex(data, a, color); AddVertex(data, d, color); AddVertex(data, c, color);
    }

    private static void AddVertex(List<float> data, Vector3 p, Vector3 color)
    {
        data.Add(p.X); data.Add(p.Y); data.Add(p.Z);
        data.Add(color.X); data.Add(color.Y); data.Add(color.Z);
    }

    private static int CreateShaderProgram(string vertexSource, string fragmentSource)
    {
        var vertex = CompileShader(ShaderType.VertexShader, vertexSource);
        var fragment = CompileShader(ShaderType.FragmentShader, fragmentSource);
        var program = GL.CreateProgram();
        GL.AttachShader(program, vertex);
        GL.AttachShader(program, fragment);
        GL.LinkProgram(program);
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out var success);
        if (success == 0)
            throw new InvalidOperationException($"Shader link failed: {GL.GetProgramInfoLog(program)}");
        GL.DetachShader(program, vertex);
        GL.DetachShader(program, fragment);
        GL.DeleteShader(vertex);
        GL.DeleteShader(fragment);
        return program;
    }

    private static int CompileShader(ShaderType type, string source)
    {
        var shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out var success);
        if (success == 0)
            throw new InvalidOperationException($"Shader compile failed: {GL.GetShaderInfoLog(shader)}");
        return shader;
    }

    private const string VertexShaderSource = """
        #version 330 core
        layout (location = 0) in vec3 aPosition;
        layout (location = 1) in vec3 aNormal;
        layout (location = 2) in vec3 aColor;
        uniform mat4 uModel;
        uniform mat4 uView;
        uniform mat4 uProjection;
        out vec3 vColor;
        out vec3 vNormal;
        out vec3 vWorldPosition;
        void main()
        {
            vec4 worldPosition = uModel * vec4(aPosition, 1.0);
            vWorldPosition = worldPosition.xyz;
            vNormal = mat3(uModel) * aNormal;
            vColor = aColor;
            gl_Position = uProjection * uView * worldPosition;
        }
        """;

    private const string FragmentShaderSource = """
        #version 330 core
        in vec3 vColor;
        in vec3 vNormal;
        in vec3 vWorldPosition;
        uniform vec3 uCameraPosition;
        out vec4 FragColor;
        void main()
        {
            vec3 normal = normalize(vNormal);
            vec3 lightDirection = normalize(vec3(-0.35, 0.85, 0.42));
            float diffuse = max(dot(normal, lightDirection), 0.0);
            float lighting = 0.34 + diffuse * 0.76;
            vec3 litColor = vColor * lighting;

            float distanceToCamera = length(vWorldPosition - uCameraPosition);
            float fog = clamp((distanceToCamera - 90.0) / 500.0, 0.0, 0.72);
            vec3 skyColor = vec3(0.52, 0.72, 0.88);
            FragColor = vec4(mix(litColor, skyColor, fog), 1.0);
        }
        """;
}
