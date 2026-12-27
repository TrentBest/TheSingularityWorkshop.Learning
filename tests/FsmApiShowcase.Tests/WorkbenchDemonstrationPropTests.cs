using TheSingularityWorkshop.Learning.FsmApiShowcase;
using Xunit;

namespace TheSingularityWorkshop.Learning.Tests;

public sealed class WorkbenchDemonstrationPropTests
{
    [Fact]
    public void Create_ProducesVisibleSceneGeometryAtTheWorkbench()
    {
        var geometry = WorkbenchDemonstrationProp.Create(1, 12f, -4f, applied: false);

        Assert.Equal(1UL, geometry.Revision);
        Assert.NotEmpty(geometry.Vertices);
        Assert.NotEmpty(geometry.Indices);
        Assert.All(geometry.Vertices, vertex =>
        {
            Assert.InRange(vertex.Position.X, 11f, 13f);
            Assert.InRange(vertex.Position.Z, -7f, -1f);
        });
    }

    [Fact]
    public void Create_ChangesShapeAndTintWhenTheHostAppliesTheDemonstration()
    {
        var inactive = WorkbenchDemonstrationProp.Create(1, 0f, 0f, applied: false);
        var active = WorkbenchDemonstrationProp.Create(2, 0f, 0f, applied: true);

        Assert.NotEqual(inactive.Revision, active.Revision);
        Assert.Equal(inactive.Indices.Count, active.Indices.Count);
        Assert.NotEqual(inactive.Vertices[36].Color, active.Vertices[36].Color);
        Assert.NotEqual(
            inactive.Vertices.Max(vertex => vertex.Position.Y),
            active.Vertices.Max(vertex => vertex.Position.Y));
    }
}
