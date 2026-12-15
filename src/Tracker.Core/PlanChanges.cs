namespace Tracker.Core;

/// <summary>Transitions for the demo's working copy. The input plan is never modified.</summary>
public static class PlanChanges
{
    public static Implementation Advance(Implementation plan, string milestoneId, DateOnly asOf)
    {
        var milestone = plan.Milestones.FirstOrDefault(m => m.Id == milestoneId)
            ?? throw new ArgumentException("Unknown milestone.", nameof(milestoneId));
        if (!LaunchPolicy.Assess(plan, asOf).Actionable.Any(m => m.Id == milestoneId))
            throw new InvalidOperationException("This milestone cannot move forward. Check its blockers and prerequisites.");

        var status = milestone.Status == MilestoneStatus.Planned ? MilestoneStatus.InProgress : MilestoneStatus.Complete;
        return plan with
        {
            Milestones = plan.Milestones.Select(m => m.Id == milestoneId ? m with { Status = status } : m).ToArray()
        };
    }

    public static Implementation Resolve(Implementation plan, string blockerId)
    {
        if (!plan.Blockers.Any(b => b.Id == blockerId))
            throw new ArgumentException("Unknown blocker.", nameof(blockerId));
        return plan with
        {
            Blockers = plan.Blockers.Select(b => b.Id == blockerId ? b with { Resolved = true } : b).ToArray()
        };
    }
}
