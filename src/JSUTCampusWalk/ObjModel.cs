using System.Globalization;
using OpenTK.Mathematics;

namespace JSUTCampusWalk;

internal sealed class ObjModel
{
    // Interleaved vertex layout: position (3), normal (3), diffuse color (3).
    public float[] Vertices { get; }
    public int VertexCount => Vertices.Length / 9;
    public Vector3 Center { get; }
    public float Scale { get; }

    private ObjModel(float[] vertices, Vector3 center, float scale)
    {
        Vertices = vertices;
        Center = center;
        Scale = scale;
    }

    public static ObjModel Load(string path, float targetSize = 220f)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("OBJ model not found.", path);

        var positions = new List<Vector3>();
        var triangles = new List<float>();
        var materials = new Dictionary<string, Vector3>(StringComparer.OrdinalIgnoreCase);
        var currentMaterial = new Vector3(0.72f, 0.72f, 0.72f);
        var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;

        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;

            switch (parts[0])
            {
                case "mtllib" when parts.Length >= 2:
                    // Blender normally writes one material library per line.
                    foreach (var library in parts.Skip(1))
                    {
                        var mtlPath = Path.Combine(directory, library);
                        if (File.Exists(mtlPath)) ReadMaterials(mtlPath, materials);
                    }
                    break;

                case "usemtl" when parts.Length >= 2:
                    if (materials.TryGetValue(parts[1], out var materialColor))
                        currentMaterial = materialColor;
                    break;

                case "v" when parts.Length >= 4:
                    positions.Add(new Vector3(Parse(parts[1]), Parse(parts[2]), Parse(parts[3])));
                    break;

                case "f" when parts.Length >= 4:
                    var face = new List<int>();
                    for (var i = 1; i < parts.Length; i++)
                    {
                        var fields = parts[i].Split('/');
                        var index = ParseIndex(fields[0], positions.Count);
                        if (index < 0 || index >= positions.Count)
                            throw new InvalidDataException($"OBJ face references missing vertex: {line}");
                        face.Add(index);
                    }

                    // Fan triangulation; normals are derived from each triangle.
                    for (var i = 1; i < face.Count - 1; i++)
                    {
                        var a = positions[face[0]];
                        var b = positions[face[i]];
                        var c = positions[face[i + 1]];
                        var normal = Vector3.Cross(b - a, c - a);
                        normal = normal.LengthSquared > 1e-12f
                            ? Vector3.Normalize(normal)
                            : Vector3.UnitY;
                        AddVertex(triangles, a, normal, currentMaterial);
                        AddVertex(triangles, b, normal, currentMaterial);
                        AddVertex(triangles, c, normal, currentMaterial);
                    }
                    break;
            }
        }

        if (triangles.Count == 0)
            throw new InvalidDataException("The OBJ file contains no renderable faces.");

        var min = new Vector3(float.PositiveInfinity);
        var max = new Vector3(float.NegativeInfinity);
        for (var i = 0; i < triangles.Count; i += 9)
        {
            var p = new Vector3(triangles[i], triangles[i + 1], triangles[i + 2]);
            min = Vector3.ComponentMin(min, p);
            max = Vector3.ComponentMax(max, p);
        }

        var center = (min + max) * 0.5f;
        var extent = max - min;
        var longest = MathF.Max(extent.X, MathF.Max(extent.Y, extent.Z));
        if (longest <= 0.0001f)
            throw new InvalidDataException("The OBJ model has invalid dimensions.");

        return new ObjModel(triangles.ToArray(), center, targetSize / longest);
    }

    private static void ReadMaterials(string path, Dictionary<string, Vector3> materials)
    {
        string? name = null;
        var color = new Vector3(0.72f);
        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;

            if (parts[0] == "newmtl" && parts.Length >= 2)
            {
                if (name is not null) materials[name] = color;
                name = parts[1];
                color = new Vector3(0.72f);
            }
            else if (parts[0] == "Kd" && parts.Length >= 4)
            {
                color = Vector3.Clamp(new Vector3(Parse(parts[1]), Parse(parts[2]), Parse(parts[3])), Vector3.Zero, Vector3.One);
            }
        }
        if (name is not null) materials[name] = color;
    }

    private static int ParseIndex(string value, int count)
    {
        var index = int.Parse(value, CultureInfo.InvariantCulture);
        return index > 0 ? index - 1 : count + index;
    }

    private static float Parse(string value) =>
        float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);

    private static void AddVertex(List<float> output, Vector3 p, Vector3 normal, Vector3 color)
    {
        output.Add(p.X); output.Add(p.Y); output.Add(p.Z);
        output.Add(normal.X); output.Add(normal.Y); output.Add(normal.Z);
        output.Add(color.X); output.Add(color.Y); output.Add(color.Z);
    }

    public Matrix4 GetModelMatrix() =>
        Matrix4.CreateScale(Scale) * Matrix4.CreateTranslation(-Center * Scale);
}
