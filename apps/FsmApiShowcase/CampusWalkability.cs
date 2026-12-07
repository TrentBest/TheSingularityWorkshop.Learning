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

    /// <summary>Maps the authored classroom mesh into the FSM Workbench catalog footprint.</summary>
    public static Vector3 ToWorkbenchWorld(Vector3 localPosition, float centerX, float centerZ) =>
        new(centerX + localPosition.X * .22f, .05f + localPosition.Y * .5f, centerZ - localPosition.Z * .22f);
}
