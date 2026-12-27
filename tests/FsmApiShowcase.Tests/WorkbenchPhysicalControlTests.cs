using TheSingularityWorkshop.Learning.FsmApiShowcase;
using Xunit;

namespace TheSingularityWorkshop.Learning.Tests;

public sealed class WorkbenchPhysicalControlTests
{
    [Fact]
    public void LeverIsInsideItsConfiguredInteractionRadius()
    {
        Assert.True(WorkbenchPhysicalControl.IsWithinRange(0, 0, 1, 0));
        Assert.True(WorkbenchPhysicalControl.IsWithinRange(0, 0, WorkbenchPhysicalControl.InteractionRadius, 0));
        Assert.False(WorkbenchPhysicalControl.IsWithinRange(0, 0, WorkbenchPhysicalControl.InteractionRadius + .001f, 0));
    }

    [Fact]
    public void RangeCheckRejectsInvalidCoordinatesAndRadius()
    {
        Assert.False(WorkbenchPhysicalControl.IsWithinRange(float.NaN, 0, 0, 0));
        Assert.False(WorkbenchPhysicalControl.IsWithinRange(0, 0, 0, 0, -1));
        Assert.False(WorkbenchPhysicalControl.IsWithinRange(0, 0, 0, 0, float.PositiveInfinity));
    }

    [Fact]
    public void EpisodeRequiresAnInRangeTypedPhysicalInputBeforePrediction()
    {
        var episode = ReadyForPhysicalInput();

        Assert.False(episode.RecordPrediction(true));
        Assert.False(episode.RecordPhysicalInput(new WorkbenchPhysicalInput(WorkbenchPhysicalControl.ControlId, WorkbenchPhysicalControl.InteractionRadius + .01f)));
        Assert.False(episode.RecordPhysicalInput(new WorkbenchPhysicalInput("unknown-control", .1f)));
        Assert.True(episode.RecordPhysicalInput(new WorkbenchPhysicalInput(WorkbenchPhysicalControl.ControlId, .8f)));
        Assert.Equal(WorkbenchEpisodeStage.Prediction, episode.Stage);
        Assert.True(episode.RecordPrediction(true));
        Assert.Equal(WorkbenchEpisodeStage.Participation, episode.Stage);
    }

    [Fact]
    public void LeavingAndReenteringClearsPhysicalInputForTheNewEpisode()
    {
        var episode = ReadyForPhysicalInput();
        Assert.True(episode.RecordPhysicalInput(new WorkbenchPhysicalInput(WorkbenchPhysicalControl.ControlId, .2f)));
        Assert.True(episode.LeaveRoom());
        Assert.True(episode.EnterRoom());
        Assert.Null(episode.PhysicalInput);
        Assert.False(episode.RecordPrediction(true));
    }

    [Fact]
    public void LeverGeometryChangesWhenPulledAndIsRevisioned()
    {
        var idle = WorkbenchPhysicalControl.Create(1, 0, 0, false);
        var pulled = WorkbenchPhysicalControl.Create(2, 0, 0, true);

        Assert.NotEmpty(idle.Vertices);
        Assert.Equal(idle.Indices.Count, pulled.Indices.Count);
        Assert.NotEqual(idle.Vertices[38].Position, pulled.Vertices[38].Position);
        Assert.NotEqual(idle.Vertices[36].Color, pulled.Vertices[36].Color);
        Assert.Equal((ulong)2, pulled.Revision);
    }

    private static WorkbenchEpisode ReadyForPhysicalInput()
    {
        var episode = new WorkbenchEpisode();
        Assert.True(episode.EnterRoom());
        Assert.True(episode.BeginDemonstration());
        return episode;
    }
}
