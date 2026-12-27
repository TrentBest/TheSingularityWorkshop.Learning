using System.Numerics;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Learning.FsmApiShowcase;

/// <summary>
/// Physical Workbench lever: a Learning-owned scene control whose proximity and input
/// are translated into a typed classroom event. It does not invoke FSM_API or FSM_UserIO.
/// </summary>
public static class WorkbenchPhysicalControl
{
    public const string ControlId = "semantic-lever";
    public const float InteractionRadius = 1.15f;

    public static Vector3 WorldPosition(float buildingCenterX, float buildingCenterZ) =>
        CampusWalkability.ToWorkbenchWorld(new Vector3(-1.5f, 0, -8.2f), buildingCenterX, buildingCenterZ);

    public static bool IsWithinRange(
        float playerX, float playerZ, float controlX, float controlZ, float radius = InteractionRadius)
    {
        if (!float.IsFinite(playerX) || !float.IsFinite(playerZ) ||
            !float.IsFinite(controlX) || !float.IsFinite(controlZ) ||
            !float.IsFinite(radius) || radius < 0)
            return false;

        return Vector2.Distance(new Vector2(playerX, playerZ), new Vector2(controlX, controlZ)) <= radius;
    }

    public static VisualizerGeometry Create(
        ulong revision, float buildingCenterX, float buildingCenterZ, bool engaged)
    {
        var faces = new List<(Vector3 A, Vector3 B, Vector3 C, Vector4 Color)>();
        var baseColor = new Vector4(.24f, .34f, .32f, 1f);
        var leverColor = engaged ? new Vector4(.22f, .82f, .48f, 1f) : new Vector4(.9f, .62f, .2f, 1f);
        AddBox(faces, -1.86f, .58f, -8.48f, .72f, .12f, .56f,
            buildingCenterX, buildingCenterZ, baseColor);
        AddBox(faces, -1.58f, .70f, -8.29f, .16f,
            engaged ? .24f : .48f, .16f, buildingCenterX, buildingCenterZ, leverColor);
        AddBox(faces, -1.68f, engaged ? .91f : 1.15f, -8.30f, .34f, .08f, .24f,
            buildingCenterX, buildingCenterZ, leverColor * new Vector4(1f, 1f, .78f, 1f));

        var vertices = new List<VisualizerVertex>(faces.Count * 3);
        var indices = new List<uint>(faces.Count * 3);
        foreach (var triangle in faces)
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
