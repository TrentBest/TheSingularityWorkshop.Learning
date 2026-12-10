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

    [Fact]
    public void WorkbenchStations_AreDiscoverableAtTheirTransformedWorldPositions()
    {
        var stations = new[]
        {
            new WorkbenchStation("meaning", 0f, -8.2f, "Meaning board · Press E"),
            new WorkbenchStation("input", -6.2f, -3.2f, "Intent console · Press E"),
            new WorkbenchStation("authority", 5.8f, -3.2f, "Authority gate · Press E"),
            new WorkbenchStation("evidence", -.15f, -.2f, "Evidence terminal · Press E")
        };

        foreach (var station in stations)
        {
            var world = CampusWalkability.ToWorkbenchWorld(new Vector3(station.X, 0, station.Z), -4, 2);
            var found = CampusWalkability.FindNearbyWorkbenchStation(world.X, world.Z, -4, 2, stations);

            Assert.Equal(station.Id, found?.Id);
        }
    }

    [Fact]
    public void WorkbenchStationResolver_ReturnsNearestStationAndHonorsInteractionRadius()
    {
        var stations = new[]
        {
            new WorkbenchStation("near", 0f, 0f, "Near"),
            new WorkbenchStation("far", 5f, 0f, "Far")
        };

        var nearest = CampusWalkability.FindNearbyWorkbenchStation(0.1f, 0f, 0f, 0f, stations, 1.0f);
        var outsideRadius = CampusWalkability.FindNearbyWorkbenchStation(1.0f, 0f, 0f, 0f, [stations[0]], 1.0f);

        Assert.Equal("near", nearest?.Id);
        Assert.Null(outsideRadius);
    }

    [Fact]
    public void Movement_SlidesAlongAnObstacleWhenTheDiagonalAxisIsBlocked()
    {
        var resolved = CampusWalkability.MoveWithAxisSeparation(
            -2f, 0f, 1.5f, 1.5f,
            (x, z) => CampusWalkability.IsBlockedByBuilding(x, z, "image-tools", 0, 0, 2, 2));

        Assert.Equal(-2f, resolved.X, 3);
        Assert.Equal(1.5f, resolved.Y, 3);
    }

    [Fact]
    public void Movement_ResolvesTheSecondAxisFromTheAcceptedFirstAxis()
    {
        var resolved = CampusWalkability.MoveWithAxisSeparation(
            -2f, -2f, 1.5f, 1.5f,
            (x, z) => CampusWalkability.IsBlockedByBuilding(x, z, "image-tools", 0, 0, 2, 2));

        Assert.Equal(-.5f, resolved.X, 3);
        Assert.Equal(-.5f, resolved.Y, 3);
    }

}
