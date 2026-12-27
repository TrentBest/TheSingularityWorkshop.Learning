namespace TheSingularityWorkshop.Learning.FsmApiShowcase;

/// <summary>The deterministic stages of the Learning-owned FSM Workbench classroom episode.</summary>
public enum WorkbenchEpisodeStage
{
    Tableau,
    Welcome,
    Hook,
    Prediction,
    Participation,
    Reflection,
    Completed,
    Left
}

/// <summary>A host-observed outcome. It is evidence from the Learning host, not an FSM_API execution record.</summary>
public sealed record WorkbenchHostOutcome(
    string IntentName,
    bool RequestAccepted,
    bool EffectApplied,
    string ObservedState);

/// <summary>
/// Small, deterministic classroom episode model. The Razor component presents this state;
/// the Learning host supplies the actual policy/effect outcome.
/// </summary>
public sealed class WorkbenchEpisode
{
    public WorkbenchEpisodeStage Stage { get; private set; } = WorkbenchEpisodeStage.Tableau;
    public bool? PredictedAcceptance { get; private set; }
    public WorkbenchHostOutcome? Outcome { get; private set; }
    public WorkbenchPhysicalInput? PhysicalInput { get; private set; }

    public bool IsComplete => Stage == WorkbenchEpisodeStage.Completed &&
                              Outcome is { RequestAccepted: true, EffectApplied: true };

    public string TeacherLine => Stage switch
    {
        WorkbenchEpisodeStage.Tableau =>
            "The workbench is already in session. A physical input is waiting to become a meaningful request.",
        WorkbenchEpisodeStage.Welcome =>
            "Welcome. You arrived while the demonstration was underway. Watch what happens when a physical input is given meaning.",
        WorkbenchEpisodeStage.Hook =>
            "The demonstration is ready. Approach the illuminated lever and pull it; the room will record the physical input before we discuss its meaning.",
        WorkbenchEpisodeStage.Prediction =>
            "The lever produced a physical input. Now predict whether the Learning host will accept the semantic request that follows.",
        WorkbenchEpisodeStage.Participation =>
            $"You predicted that the host would {(PredictedAcceptance == true ? "accept" : "reject")} the request. Try the semantic request and inspect the host-owned result.",
        WorkbenchEpisodeStage.Reflection when Outcome is { RequestAccepted: false } =>
            $"The host rejected the request. {Outcome.ObservedState} The interface did not grant itself authority; revise the request or try again.",
        WorkbenchEpisodeStage.Reflection =>
            $"The request was accepted, but the expected state change was not observed. {Outcome?.ObservedState}",
        WorkbenchEpisodeStage.Completed =>
            $"You observed the complete path: physical input, semantic request, host decision, and state change. {Outcome?.ObservedState}",
        WorkbenchEpisodeStage.Left =>
            "The episode is paused. Re-enter the classroom when you are ready to continue.",
        _ => "Continue exploring the workbench."
    };

    public bool EnterRoom()
    {
        if (Stage != WorkbenchEpisodeStage.Tableau && Stage != WorkbenchEpisodeStage.Left)
            return false;

        Stage = WorkbenchEpisodeStage.Welcome;
        PredictedAcceptance = null;
        PhysicalInput = null;
        Outcome = null;
        return true;
    }

    public bool BeginDemonstration()
    {
        if (Stage != WorkbenchEpisodeStage.Welcome)
            return false;

        Stage = WorkbenchEpisodeStage.Hook;
        return true;
    }

    public bool RecordPhysicalInput(WorkbenchPhysicalInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (Stage != WorkbenchEpisodeStage.Hook ||
            !string.Equals(input.ControlId, WorkbenchPhysicalControl.ControlId, StringComparison.Ordinal) ||
            !float.IsFinite(input.Distance) ||
            input.Distance < 0 ||
            input.Distance > WorkbenchPhysicalControl.InteractionRadius)
            return false;

        PhysicalInput = input;
        Stage = WorkbenchEpisodeStage.Prediction;
        return true;
    }

    public bool RecordPrediction(bool expectsAcceptance)
    {
        if (Stage != WorkbenchEpisodeStage.Prediction || PhysicalInput is null)
            return false;

        PredictedAcceptance = expectsAcceptance;
        Stage = WorkbenchEpisodeStage.Participation;
        return true;
    }

    public bool ObserveHostOutcome(WorkbenchHostOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        if (Stage != WorkbenchEpisodeStage.Participation ||
            string.IsNullOrWhiteSpace(outcome.IntentName) ||
            string.IsNullOrWhiteSpace(outcome.ObservedState) ||
            (outcome.EffectApplied && !outcome.RequestAccepted))
            return false;

        Outcome = outcome;
        Stage = outcome.RequestAccepted && outcome.EffectApplied
            ? WorkbenchEpisodeStage.Completed
            : WorkbenchEpisodeStage.Reflection;
        return true;
    }

    public bool Retry()
    {
        if (Stage != WorkbenchEpisodeStage.Reflection)
            return false;

        Outcome = null;
        Stage = WorkbenchEpisodeStage.Participation;
        return true;
    }

    public bool LeaveRoom()
    {
        if (Stage is WorkbenchEpisodeStage.Tableau or WorkbenchEpisodeStage.Left)
            return false;

        Stage = WorkbenchEpisodeStage.Left;
        return true;
    }

    public void Reset()
    {
        Stage = WorkbenchEpisodeStage.Tableau;
        PredictedAcceptance = null;
        PhysicalInput = null;
        Outcome = null;
    }
}

/// <summary>A typed physical interaction observed by the Learning host.</summary>
public sealed record WorkbenchPhysicalInput(string ControlId, float Distance);
