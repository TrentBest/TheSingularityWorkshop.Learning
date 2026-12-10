using System.Numerics;

namespace TheSingularityWorkshop.Learning.FsmApiShowcase;

/// <summary>
/// Walkability rules for catalog-backed campus buildings. The FSM Workbench is a
/// Learning-owned walk-in teaching room; other catalog buildings remain solid.
/// </summary>
public static class CampusWalkability
{
    public static bool IsBlockedByBuilding(
        float playerX,
        float playerZ,
        string buildingId,
        float centerX,
        float centerZ,
        float width,
        float depth)
    {
        var offsetX = Math.Abs(playerX - centerX);
        var offsetZ = Math.Abs(playerZ - centerZ);

        if (!string.Equals(buildingId, "fsm-bench", StringComparison.Ordinal))
            return offsetX < width / 2f + .55f && offsetZ < depth / 2f + .55f;

        // Preserve the wall envelope, but allow movement through the north doorway
        // and throughout the room's interior. The room mesh supplies the visible shell.
        var insideRoom = offsetX < width / 2f - .25f &&
                         playerZ > centerZ - depth / 2f + .25f &&
                         playerZ < centerZ + depth / 2f - .25f;
        if (insideRoom)
            return false;

        var intersectsEnvelope = offsetX < width / 2f + .55f &&
                                 offsetZ < depth / 2f + .55f;
        if (!intersectsEnvelope)
            return false;

        var doorway = offsetX < .9f && playerZ < centerZ - depth / 2f + .6f;
        return !doorway;
    }

    /// <summary>Finds the closest inspectable station within the learner interaction radius.</summary>
    public static WorkbenchStation? FindNearbyWorkbenchStation(
        float playerX,
        float playerZ,
        float buildingCenterX,
        float buildingCenterZ,
        IReadOnlyList<WorkbenchStation> stations,
        float interactionRadius = 1.0f)
    {
        ArgumentNullException.ThrowIfNull(stations);
        return stations
            .Select(station =>
            {
                var world = ToWorkbenchWorld(new Vector3(station.X, 0, station.Z), buildingCenterX, buildingCenterZ);
                var distance = Vector2.Distance(new Vector2(playerX, playerZ), new Vector2(world.X, world.Z));
                return (Station: station, Distance: distance);
            })
            .Where(item => item.Distance < interactionRadius)
            .OrderBy(item => item.Distance)
            .Select(item => item.Station)
            .FirstOrDefault();
    }

    /// <summary>Maps the authored classroom mesh into the FSM Workbench catalog footprint.</summary>

    /// <summary>
    /// Applies movement one axis at a time so a blocked diagonal step can still slide
    /// along an adjacent wall instead of trapping the learner at the corner.
    /// </summary>
    public static Vector2 MoveWithAxisSeparation(
        float playerX,
        float playerZ,
        float deltaX,
        float deltaZ,
        Func<float, float, bool> isBlocked)
    {
        ArgumentNullException.ThrowIfNull(isBlocked);

        var nextX = playerX + deltaX;
        if (!isBlocked(nextX, playerZ))
            playerX = nextX;

        var nextZ = playerZ + deltaZ;
        if (!isBlocked(playerX, nextZ))
            playerZ = nextZ;

        return new Vector2(playerX, playerZ);
    }

    public static Vector3 ToWorkbenchWorld(Vector3 localPosition, float centerX, float centerZ) =>
        new(centerX + localPosition.X * .22f, .05f + localPosition.Y * .5f, centerZ - localPosition.Z * .22f);
}

/// <summary>A Learning-owned inspectable stop inside the FSM Workbench.</summary>
public sealed record WorkbenchStation(string Id, float X, float Z, string Prompt);
