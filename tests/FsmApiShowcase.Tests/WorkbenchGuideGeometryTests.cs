using TheSingularityWorkshop.Learning.FsmApiShowcase;
using Xunit;

namespace TheSingularityWorkshop.Learning.Tests;

public sealed class WorkbenchGuideGeometryTests
{
    [Fact]
    public void Create_ProducesAWorldSpaceGuideBesideTheDemonstrationTable()
    {
        var geometry = WorkbenchGuideGeometry.Create(4, 10f, 20f, WorkbenchGuidePose.Tableau);

        Assert.Equal((ulong)4, geometry.Revision);
        Assert.NotEmpty(geometry.Vertices);
        Assert.NotEmpty(geometry.Indices);
        Assert.All(geometry.Vertices, vertex =>
        {
            Assert.InRange(vertex.Position.X, 10.15f, 10.65f);
            Assert.InRange(vertex.Position.Z, 21.2f, 21.8f);
        });
    }

    [Fact]
    public void ArrivalTurnsTheGuideTowardTheLearnerAndChangesItsAttentionMarker()
    {
        var tableau = WorkbenchGuideGeometry.Create(5, 0f, 0f, WorkbenchGuidePose.Tableau);
        var arrival = WorkbenchGuideGeometry.Create(6, 0f, 0f, WorkbenchGuidePose.WelcomingLearner);

        Assert.Equal(tableau.Indices.Count, arrival.Indices.Count);
        Assert.Equal(tableau.Vertices.Count, arrival.Vertices.Count);
        Assert.NotEqual(tableau.Vertices[216].Position, arrival.Vertices[216].Position);
        Assert.NotEqual(tableau.Vertices[216].Color, arrival.Vertices[216].Color);
        Assert.Equal((ulong)6, arrival.Revision);
    }

    [Fact]
    public void GuidePerformanceChangesAcrossTheEpisodeAndRemainsDeterministic()
    {
        var poses = Enum.GetValues<WorkbenchGuidePose>()
            .Select((pose, index) => WorkbenchGuideGeometry.Create((ulong)(10 + index), 3f, -2f, pose))
            .ToArray();
        Assert.All(poses, geometry => { Assert.NotEmpty(geometry.Vertices); Assert.NotEmpty(geometry.Indices); });
        Assert.All(poses.Skip(1), geometry => Assert.Equal(poses[0].Indices.Count, geometry.Indices.Count));
        Assert.NotEqual(poses[0].Vertices[216].Position, poses[1].Vertices[216].Position);
        for (var index = 2; index < poses.Length; index++)
            Assert.NotEqual(poses[index - 1].Vertices[180].Position, poses[index].Vertices[180].Position);
        var repeat = WorkbenchGuideGeometry.Create(14, 3f, -2f, WorkbenchGuidePose.PresentingOutcome);
        Assert.Equal(poses[^1].Vertices, repeat.Vertices);
        Assert.Equal(poses[^1].Indices, repeat.Indices);
    }
}
