using System.Numerics;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Learning.FsmApiShowcase;

/// <summary>
/// Builds the visible Learning-owned Workbench demonstration prop.
/// The indicator is scene geometry; its state is not an FSM_API execution result.
/// </summary>
public static class WorkbenchDemonstrationProp
{
    public static VisualizerGeometry Create(ulong revision, float buildingCenterX, float buildingCenterZ, bool applied)
    {
        var triangles = new List<(Vector3 A, Vector3 B, Vector3 C, Vector4 Color)>();
        var body = applied ? new Vector4(.18f, .78f, .48f, 1f) : new Vector4(.86f, .58f, .2f, 1f);
        var highlight = applied ? new Vector4(.55f, 1f, .72f, 1f) : new Vector4(1f, .84f, .42f, 1f);

        // The small instrument sits on the central demonstration table.
        AddBox(triangles, -.34f, .59f, -8.28f, .52f, .12f, .52f,
            buildingCenterX, buildingCenterZ, new Vector4(.22f, .3f, .28f, 1f));
        AddBox(triangles, -.22f, .71f, -8.16f, .28f, applied ? .5f : .27f, .28f,
            buildingCenterX, buildingCenterZ, body);
        AddBox(triangles, -.18f, applied ? 1.19f : .96f, -8.12f, .2f, .08f, .2f,
            buildingCenterX, buildingCenterZ, highlight);

        var vertices = new List<VisualizerVertex>(triangles.Count * 3);
        var indices = new List<uint>(triangles.Count * 3);
        foreach (var triangle in triangles)
        {
            var normal = Vector3.Normalize(Vector3.Cross(triangle.B - triangle.A, triangle.C - triangle.A));
            var first = (uint)vertices.Count;
            vertices.Add(new VisualizerVertex(triangle.A, normal, Vector2.Zero, triangle.Color));
            vertices.Add(new VisualizerVertex(triangle.B, normal, Vector2.Zero, triangle.Color));
            vertices.Add(new VisualizerVertex(triangle.C, normal, Vector2.Zero, triangle.Color));
            indices.Add(first);
            indices.Add(first + 1);
            indices.Add(first + 2);
        }

        return new VisualizerGeometry(revision, vertices, indices);
    }

    private static void AddBox(
        List<(Vector3 A, Vector3 B, Vector3 C, Vector4 Color)> target,
        float x, float y, float z, float sx, float sy, float sz,
        float centerX, float centerZ, Vector4 color)
    {
        Vector3 Point(float px, float py, float pz) =>
            CampusWalkability.ToWorkbenchWorld(new Vector3(px, py, pz), centerX, centerZ);

        var a = Point(x, y, z); var b = Point(x + sx, y, z);
        var c = Point(x + sx, y + sy, z); var d = Point(x, y + sy, z);
        var e = Point(x, y, z + sz); var f = Point(x + sx, y, z + sz);
        var g = Point(x + sx, y + sy, z + sz); var h = Point(x, y + sy, z + sz);
        AddQuad(target, a, b, c, d, color);
        AddQuad(target, f, e, h, g, color * new Vector4(.78f, .78f, .78f, 1f));
        AddQuad(target, e, a, d, h, color * new Vector4(.88f, .88f, .88f, 1f));
        AddQuad(target, b, f, g, c, color * new Vector4(.84f, .84f, .84f, 1f));
        AddQuad(target, d, c, g, h, color);
        AddQuad(target, e, f, b, a, color * new Vector4(.68f, .68f, .68f, 1f));
    }

    private static void AddQuad(
        List<(Vector3 A, Vector3 B, Vector3 C, Vector4 Color)> target,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector4 color)
    {
        target.Add((a, b, c, color));
        target.Add((a, c, d, color));
    }
}
