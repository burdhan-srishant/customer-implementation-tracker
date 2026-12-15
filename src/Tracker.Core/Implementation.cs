namespace Tracker.Core;

public enum MilestoneStatus { Planned, InProgress, Complete }
public enum LaunchReadiness { Blocked, AtRisk, OnTrack, Ready }

public sealed record Milestone(string Id, string Name, string Owner, DateOnly DueDate,
    bool Required, MilestoneStatus Status, IReadOnlyList<string> DependsOn);
public sealed record Blocker(string Id, string MilestoneId, string Summary, string Owner, bool Resolved);
public sealed record Implementation(string Id, string Customer, string Summary, DateOnly LaunchDate,
    IReadOnlyList<Milestone> Milestones, IReadOnlyList<Blocker> Blockers);

public sealed record LaunchAssessment(LaunchReadiness Readiness, int CompletedRequired, int TotalRequired,
    IReadOnlyList<Milestone> Overdue, IReadOnlyList<Milestone> Actionable,
    IReadOnlyList<Blocker> BlockingIssues, string Explanation);

public static class LaunchPolicy
{
    public static LaunchAssessment Assess(Implementation plan, DateOnly asOf)
    {
        Validate(plan);

        var byId = plan.Milestones.ToDictionary(m => m.Id, StringComparer.Ordinal);
        // A prerequisite of a launch gate is itself a launch gate, even if not marked required.
        var gates = new HashSet<string>(StringComparer.Ordinal);
        foreach (var milestone in plan.Milestones.Where(m => m.Required)) AddGate(milestone.Id);

        var incomplete = plan.Milestones.Where(m => gates.Contains(m.Id) && m.Status != MilestoneStatus.Complete).ToArray();
        var overdue = incomplete.Where(m => m.DueDate < asOf).OrderBy(m => m.DueDate).ThenBy(m => m.Id, StringComparer.Ordinal).ToArray();
        var issues = plan.Blockers.Where(b => !b.Resolved && gates.Contains(b.MilestoneId)).ToArray();
        var blockedIds = plan.Blockers.Where(b => !b.Resolved).Select(b => b.MilestoneId).ToHashSet(StringComparer.Ordinal);
        var clearedDependencies = new Dictionary<string, bool>(StringComparer.Ordinal);
        var actionable = plan.Milestones.Where(m => m.Status != MilestoneStatus.Complete &&
            !blockedIds.Contains(m.Id) && m.DependsOn.All(IsCleared))
            .OrderByDescending(m => gates.Contains(m.Id)).ThenBy(m => m.DueDate).ThenBy(m => m.Id, StringComparer.Ordinal).ToArray();

        var (readiness, explanation) = (issues.Length, incomplete.Length, overdue.Length) switch
        {
            (> 0, _, _) => (LaunchReadiness.Blocked, "Resolve open blockers on launch milestones or their prerequisites."),
            (0, 0, _) => (LaunchReadiness.Ready, "All launch milestones and their prerequisites are complete."),
            (_, _, > 0) => (LaunchReadiness.AtRisk, "At least one launch milestone or prerequisite is overdue."),
            _ when plan.LaunchDate <= asOf => (LaunchReadiness.AtRisk, "Launch is due or past due with unfinished milestones."),
            _ => (LaunchReadiness.OnTrack, "No launch milestone is overdue or blocked.")
        };
        return new(readiness, gates.Count - incomplete.Length, gates.Count, overdue, actionable, issues, explanation);

        bool IsCleared(string id)
        {
            if (clearedDependencies.TryGetValue(id, out var result)) return result;
            var m = byId[id];
            return clearedDependencies[id] = m.Status == MilestoneStatus.Complete &&
                !blockedIds.Contains(id) && m.DependsOn.All(IsCleared);
        }

        void AddGate(string id)
        {
            if (!gates.Add(id)) return;
            foreach (var prerequisite in byId[id].DependsOn) AddGate(prerequisite);
        }
    }

    private static void Validate(Implementation plan)
    {
        if (plan.Milestones.Count == 0 || !plan.Milestones.Any(m => m.Required))
            throw new ArgumentException("At least one explicit launch milestone is required.", nameof(plan));
        var byId = new Dictionary<string, Milestone>(StringComparer.Ordinal);
        foreach (var m in plan.Milestones)
        {
            if (string.IsNullOrWhiteSpace(m.Id) || string.IsNullOrWhiteSpace(m.Name) ||
                string.IsNullOrWhiteSpace(m.Owner) || !Enum.IsDefined(m.Status) || !byId.TryAdd(m.Id, m))
                throw new ArgumentException("Milestones must have unique IDs, names, owners and valid statuses.", nameof(plan));
        }
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var visiting = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in plan.Milestones) Visit(m);
        var blockers = new HashSet<string>(StringComparer.Ordinal);
        foreach (var b in plan.Blockers)
        {
            if (string.IsNullOrWhiteSpace(b.Id) || !blockers.Add(b.Id) || !byId.ContainsKey(b.MilestoneId))
                throw new ArgumentException("Blockers must have unique IDs and reference known milestones.", nameof(plan));
        }

        void Visit(Milestone m)
        {
            if (visited.Contains(m.Id)) return;
            if (!visiting.Add(m.Id)) throw new ArgumentException("Milestone dependencies cannot contain cycles.", nameof(plan));
            foreach (var id in m.DependsOn)
            {
                if (!byId.TryGetValue(id, out var prerequisite))
                    throw new ArgumentException("Unknown milestone dependency.", nameof(plan));
                Visit(prerequisite);
                if (m.Status == MilestoneStatus.Complete && prerequisite.Status != MilestoneStatus.Complete)
                    throw new ArgumentException("A complete milestone cannot have an incomplete prerequisite.", nameof(plan));
            }
            visiting.Remove(m.Id);
            visited.Add(m.Id);
        }
    }
}
