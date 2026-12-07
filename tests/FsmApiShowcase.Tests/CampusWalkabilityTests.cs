using System.Numerics;
using TheSingularityWorkshop.Learning.FsmApiShowcase;
using Xunit;

namespace TheSingularityWorkshop.Learning.Tests;

public sealed class CampusWalkabilityTests
{
    [Fact]
    public void OrdinaryCatalogBuilding_RemainsSolid()
    {
        Assert.True(CampusWalkability.IsBlockedByBuilding(0, 0, "image-tools", 0, 0, 5, 4));
        Assert.False(CampusWalkability.IsBlockedByBuilding(5, 0, "image-tools", 0, 0, 5, 4));
    }

    [Fact]
    public void Workbench_AllowsEntryThroughNorthDoorway()
    {
        Assert.False(CampusWalkability.IsBlockedByBuilding(0, -2.2f, "fsm-bench", 0, 0, 5, 4));
    }

    [Fact]
    public void Workbench_AllowsMovementWithinClassroom()
    {
        Assert.False(CampusWalkability.IsBlockedByBuilding(0, 0, "fsm-bench", 0, 0, 5, 4));
        Assert.False(CampusWalkability.IsBlockedByBuilding(1, 1, "fsm-bench", 0, 0, 5, 4));
    }

    [Fact]
    public void Workbench_BlocksSideAndRearWalls()
    {
        Assert.True(CampusWalkability.IsBlockedByBuilding(2.6f, 0, "fsm-bench", 0, 0, 5, 4));
        Assert.True(CampusWalkability.IsBlockedByBuilding(0, 2.2f, "fsm-bench", 0, 0, 5, 4));
    }

    [Fact]
    public void Workbench_DoesNotCreateAnOpeningBesideTheDoor()
    {
        Assert.True(CampusWalkability.IsBlockedByBuilding(1.2f, -2.2f, "fsm-bench", 0, 0, 5, 4));
    }

    [Fact]
    public void ClassroomMesh_IsPlacedAtTheCatalogBuildingAndFacesNorth()
    {
        var world = CampusWalkability.ToWorkbenchWorld(new Vector3(10, 4, 11), -4, 2);

        Assert.Equal(-1.8f, world.X, 3);
        Assert.Equal(2.05f, world.Y, 3);
        Assert.Equal(-.42f, world.Z, 3);
    }
}
