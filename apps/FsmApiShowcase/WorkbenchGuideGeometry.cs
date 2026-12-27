using System.Numerics;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Learning.FsmApiShowcase;

/// <summary>Authored, deterministic performance cues for the Workbench guide.</summary>
public enum WorkbenchGuidePose { Tableau, WelcomingLearner, InvitingLever, ConsideringPrediction, PresentingOutcome }

/// <summary>
/// Builds the scripted Workbench guide as separate scene geometry.
/// Its facing direction is a presentation cue, not an autonomous agent or runtime actor.
/// </summary>
public static class WorkbenchGuideGeometry
{
    public static VisualizerGeometry Create(
        ulong revision,
        float buildingCenterX,
        float buildingCenterZ,
        WorkbenchGuidePose pose)
    {
        var faces = new List<(Vector3 A, Vector3 B, Vector3 C, Vector4 Color)>();
        var coat = new Vector4(.22f, .39f, .38f, 1f);
        var trim = pose switch
        {
            WorkbenchGuidePose.Tableau => new Vector4(.78f, .68f, .42f, 1f),
            WorkbenchGuidePose.WelcomingLearner => new Vector4(.45f, .92f, .72f, 1f),
            WorkbenchGuidePose.InvitingLever => new Vector4(.98f, .72f, .32f, 1f),
            WorkbenchGuidePose.ConsideringPrediction => new Vector4(.48f, .78f, .98f, 1f),
            WorkbenchGuidePose.PresentingOutcome => new Vector4(.55f, .94f, .62f, 1f),
            _ => throw new ArgumentOutOfRangeException(nameof(pose))
        };
        var face = new Vector4(.78f, .62f, .46f, 1f);
        var facing = pose is WorkbenchGuidePose.WelcomingLearner or WorkbenchGuidePose.InvitingLever or WorkbenchGuidePose.PresentingOutcome ? -1f : 1f;

        // ORA stands beside the central demonstration table, facing the instrument
        // before arrival and turning toward the doorway when the episode begins.
        AddBox(faces, 1.15f, .05f, -6.9f, .72f, 1.02f, .42f, buildingCenterX, buildingCenterZ, coat);
        AddBox(faces, 1.22f, 1.08f, -6.84f, .58f, .62f, .48f, buildingCenterX, buildingCenterZ, face);
        AddBox(faces, 1.12f, .02f, -6.82f, .2f, .48f, .28f, buildingCenterX, buildingCenterZ, new Vector4(.16f, .23f, .25f, 1f));
        AddBox(faces, 1.48f, .02f, -6.82f, .2f, .48f, .28f, buildingCenterX, buildingCenterZ, new Vector4(.16f, .23f, .25f, 1f));
        AddBox(faces, .91f, .58f, -6.8f, .22f, .62f, .3f, buildingCenterX, buildingCenterZ, coat);
        var (armX, armY, armZ, armWidth, armHeight, armDepth) = pose switch
        {
            WorkbenchGuidePose.InvitingLever => (.62f, .43f, -7.08f, .78f, .18f, .22f),
            WorkbenchGuidePose.ConsideringPrediction => (1.68f, 1.03f, -6.8f, .22f, .38f, .3f),
            WorkbenchGuidePose.PresentingOutcome => (.58f, .88f, -6.62f, .72f, .18f, .22f),
            _ => (1.68f, .58f, -6.8f, .22f, .62f, .3f)
        };
        AddBox(faces, armX, armY, armZ, armWidth, armHeight, armDepth, buildingCenterX, buildingCenterZ, coat);

        // A narrow eye/attention plate is placed on the side the guide is facing.
        var eyeZ = facing > 0 ? -6.31f : -7.02f;
        AddBox(faces, 1.31f, 1.39f, eyeZ, .34f, .1f, .035f,
            buildingCenterX, buildingCenterZ, trim);
        AddBox(faces, 1.12f, .78f, -6.29f, .24f, .18f, .055f,
            buildingCenterX, buildingCenterZ, trim);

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
        AddQuad(target, f, e, h, g, color);
        AddQuad(target, e, a, d, h, color);
        AddQuad(target, b, f, g, c, color);
        AddQuad(target, d, c, g, h, color);
        AddQuad(target, e, f, b, a, color);
    }

    private static void AddQuad(
        List<(Vector3 A, Vector3 B, Vector3 C, Vector4 Color)> target,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector4 color)
    {
        target.Add((a, b, c, color));
        target.Add((a, c, d, color));
    }
}
