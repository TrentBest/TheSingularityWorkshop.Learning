using TheSingularityWorkshop.Learning.FsmApiShowcase;
using Xunit;

namespace TheSingularityWorkshop.Learning.Tests;

public sealed class WorkbenchGuideGeometryTests
{
    [Fact]
    public void Create_ProducesAWorldSpaceGuideBesideTheDemonstrationTable()
    {
        var geometry = WorkbenchGuideGeometry.Create(4, 10f, 20f, attendingLearner: false);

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
        var tableau = WorkbenchGuideGeometry.Create(5, 0f, 0f, attendingLearner: false);
        var arrival = WorkbenchGuideGeometry.Create(6, 0f, 0f, attendingLearner: true);

        Assert.Equal(tableau.Indices.Count, arrival.Indices.Count);
        Assert.Equal(tableau.Vertices.Count, arrival.Vertices.Count);
        Assert.NotEqual(tableau.Vertices[216].Position, arrival.Vertices[216].Position);
        Assert.NotEqual(tableau.Vertices[216].Color, arrival.Vertices[216].Color);
        Assert.Equal((ulong)6, arrival.Revision);
    }

    [Fact]
    public void SameAttentionStateProducesDeterministicGeometry()
    {
        var first = WorkbenchGuideGeometry.Create(7, 3f, -2f, attendingLearner: true);
        var second = WorkbenchGuideGeometry.Create(7, 3f, -2f, attendingLearner: true);

        Assert.Equal(first.Vertices, second.Vertices);
        Assert.Equal(first.Indices, second.Indices);
    }
}
