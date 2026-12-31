using JSUTCampusWalk;
using Xunit;

namespace JSUTCampusWalk.Tests;

public sealed class ObjModelTests
{
    [Fact]
    public void Load_TriangulatesQuad_AndReadsDiffuseMaterial()
    {
        using var fixture = new ObjFixture();
        fixture.Write("sample.mtl", """
            newmtl brick
            Kd 0.10 0.20 0.30
            """);
        fixture.Write("sample.obj", """
            mtllib sample.mtl
            usemtl brick
            v 0 0 0
            v 1 0 0
            v 1 1 0
            v 0 1 0
            f 1 2 3 4
            """);

        var model = ObjModel.Load(fixture.PathOf("sample.obj"), targetSize: 10f);

        Assert.Equal(6, model.VertexCount);
        Assert.Equal(0.10f, model.Vertices[6], 3);
        Assert.Equal(0.20f, model.Vertices[7], 3);
        Assert.Equal(0.30f, model.Vertices[8], 3);
        Assert.Equal(10f, model.Scale, 3);
        Assert.Equal(0.5f, model.Center.X, 3);
        Assert.Equal(0.5f, model.Center.Y, 3);
    }

    [Fact]
    public void Load_SupportsNegativeFaceIndices()
    {
        using var fixture = new ObjFixture();
        fixture.Write("negative.obj", """
            v 0 0 0
            v 2 0 0
            v 0 2 0
            f -3 -2 -1
            """);

        var model = ObjModel.Load(fixture.PathOf("negative.obj"));

        Assert.Equal(3, model.VertexCount);
        Assert.Equal(0f, model.Vertices[0], 3);
        Assert.Equal(2f, model.Vertices[9], 3);
    }

    [Fact]
    public void Load_RejectsFileWithoutFaces()
    {
        using var fixture = new ObjFixture();
        fixture.Write("empty.obj", "v 0 0 0\nv 1 0 0\n");

        Assert.Throws<InvalidDataException>(() => ObjModel.Load(fixture.PathOf("empty.obj")));
    }

    private sealed class ObjFixture : IDisposable
    {
        private readonly string _directory = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(), "JSUTCampusWalk.Tests", Guid.NewGuid().ToString("N"));

        public ObjFixture() => Directory.CreateDirectory(_directory);

        public string PathOf(string name) => System.IO.Path.Combine(_directory, name);

        public void Write(string name, string content) => File.WriteAllText(PathOf(name), content);

        public void Dispose()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, recursive: true);
        }
    }
}
