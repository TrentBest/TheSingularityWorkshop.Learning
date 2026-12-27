using TheSingularityWorkshop.Learning.FsmApiShowcase;
using Xunit;

namespace TheSingularityWorkshop.Learning.Tests;

public sealed class WorkbenchEpisodeTests
{
    [Fact]
    public void EpisodeBeginsAsAnActiveTableauAndWelcomesOnArrival()
    {
        var episode = new WorkbenchEpisode();

        Assert.Equal(WorkbenchEpisodeStage.Tableau, episode.Stage);
        Assert.Contains("already in session", episode.TeacherLine, StringComparison.OrdinalIgnoreCase);
        Assert.True(episode.EnterRoom());
        Assert.Equal(WorkbenchEpisodeStage.Welcome, episode.Stage);
        Assert.Contains("Welcome", episode.TeacherLine);
    }

    [Fact]
    public void EpisodeRequiresTheDemonstrationAndPredictionBeforeParticipation()
    {
        var episode = new WorkbenchEpisode();
        episode.EnterRoom();

        Assert.False(episode.RecordPrediction(true));
        Assert.True(episode.BeginDemonstration());
        Assert.Equal(WorkbenchEpisodeStage.Hook, episode.Stage);
        Assert.False(episode.RecordPrediction(true));
        Assert.True(episode.RecordPhysicalInput(new WorkbenchPhysicalInput(WorkbenchPhysicalControl.ControlId, .5f)));
        Assert.Equal(WorkbenchEpisodeStage.Prediction, episode.Stage);
        Assert.True(episode.RecordPrediction(true));
        Assert.Equal(WorkbenchEpisodeStage.Participation, episode.Stage);
        Assert.True(episode.PredictedAcceptance);
    }

    [Fact]
    public void CompletionRequiresAnAcceptedRequestAndAnObservedEffect()
    {
        var episode = ReadyForParticipation();

        Assert.True(episode.ObserveHostOutcome(new WorkbenchHostOutcome(
            "Course.Enroll.fsm-userio", true, true, "Course fsm-userio is now enrolled.")));

        Assert.Equal(WorkbenchEpisodeStage.Completed, episode.Stage);
        Assert.True(episode.IsComplete);
        Assert.Contains("state change", episode.TeacherLine, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RejectedRequestProducesReflectionAndCanBeRetried()
    {
        var episode = ReadyForParticipation();

        Assert.True(episode.ObserveHostOutcome(new WorkbenchHostOutcome(
            "Course.Enroll.unknown", false, false, "The course is not in the Learning catalog.")));

        Assert.Equal(WorkbenchEpisodeStage.Reflection, episode.Stage);
        Assert.False(episode.IsComplete);
        Assert.Contains("rejected", episode.TeacherLine, StringComparison.OrdinalIgnoreCase);
        Assert.True(episode.Retry());
        Assert.Equal(WorkbenchEpisodeStage.Participation, episode.Stage);
        Assert.Null(episode.Outcome);
    }

    [Fact]
    public void EpisodeRejectsAnEffectWithoutHostAcceptance()
    {
        var episode = ReadyForParticipation();

        Assert.False(episode.ObserveHostOutcome(new WorkbenchHostOutcome(
            "Course.Enroll.fsm-userio", false, true, "Impossible outcome.")));
        Assert.Equal(WorkbenchEpisodeStage.Participation, episode.Stage);
        Assert.Null(episode.Outcome);
    }

    [Fact]
    public void EpisodeRejectsMissingEvidenceAndOutOfOrderEvents()
    {
        var episode = ReadyForParticipation();

        Assert.False(episode.ObserveHostOutcome(new WorkbenchHostOutcome(
            "Course.Enroll.fsm-userio", true, true, " ")));
        Assert.False(episode.Retry());
        Assert.Equal(WorkbenchEpisodeStage.Participation, episode.Stage);
    }

    [Fact]
    public void LeavingAndReEnteringStartsANewDeterministicEpisode()
    {
        var episode = ReadyForParticipation();
        Assert.True(episode.LeaveRoom());
        Assert.Equal(WorkbenchEpisodeStage.Left, episode.Stage);
        Assert.True(episode.EnterRoom());
        Assert.Equal(WorkbenchEpisodeStage.Welcome, episode.Stage);
        Assert.Null(episode.PredictedAcceptance);
        Assert.Null(episode.Outcome);
    }

    [Fact]
    public void ResetRestoresThePreArrivalTableau()
    {
        var episode = ReadyForParticipation();
        episode.Reset();

        Assert.Equal(WorkbenchEpisodeStage.Tableau, episode.Stage);
        Assert.False(episode.IsComplete);
        Assert.Null(episode.PredictedAcceptance);
        Assert.Null(episode.Outcome);
    }

    private static WorkbenchEpisode ReadyForParticipation()
    {
        var episode = new WorkbenchEpisode();
        Assert.True(episode.EnterRoom());
        Assert.True(episode.BeginDemonstration());
        Assert.True(episode.RecordPhysicalInput(new WorkbenchPhysicalInput(WorkbenchPhysicalControl.ControlId, .5f)));
        Assert.True(episode.RecordPrediction(true));
        return episode;
    }
}
