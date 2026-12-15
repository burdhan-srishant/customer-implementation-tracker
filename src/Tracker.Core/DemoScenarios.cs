namespace Tracker.Core;

public static class DemoScenarios
{
    public static DateOnly AsOf { get; } = new(2027, 2, 9);

    public static IReadOnlyList<Implementation> Create() =>
    [
        new("northstar", "Northstar Clinics", "Roll out a shared appointment platform to four fictional clinics.", Day(19),
        [
            new("kickoff", "Kickoff & scope", "Maya Chen", Day(2), true, MilestoneStatus.Complete, []),
            new("identity", "Configure single sign-on", "Jordan Ellis", Day(8), true, MilestoneStatus.InProgress, ["kickoff"]),
            new("uat", "Customer acceptance testing", "Sam Patel", Day(12), true, MilestoneStatus.Planned, ["identity"]),
            new("training", "Train site leads", "Alex Rivera", Day(15), true, MilestoneStatus.Planned, ["kickoff"]),
            new("launch", "Sign off on go-live", "Maya Chen", Day(19), true, MilestoneStatus.Planned, ["uat", "training"])
        ],
        [new("sso-map", "identity", "Customer must approve the identity role mapping.", "Jordan Ellis", false)]),
        new("cedar", "Cedar Freight", "Onboard dispatch leads to a fictional freight scheduling platform.", Day(23),
        [
            new("kickoff", "Kickoff & scope", "Avery Brooks", Day(3), true, MilestoneStatus.Complete, []),
            new("import", "Validate dispatch data", "Sam Patel", Day(11), true, MilestoneStatus.InProgress, ["kickoff"]),
            new("uat", "Customer acceptance testing", "Jordan Ellis", Day(17), true, MilestoneStatus.Planned, ["import"]),
            new("launch", "Sign off on go-live", "Avery Brooks", Day(23), true, MilestoneStatus.Planned, ["uat"])
        ], []),
        new("quarry", "Quarry Learning", "Prepare a fictional education team to launch a new reporting workspace.", Day(16),
        [
            new("kickoff", "Kickoff & scope", "Alex Rivera", Day(2), true, MilestoneStatus.Complete, []),
            new("uat", "Customer acceptance testing", "Maya Chen", Day(6), true, MilestoneStatus.Complete, ["kickoff"]),
            new("launch", "Sign off on go-live", "Alex Rivera", Day(9), true, MilestoneStatus.Complete, ["uat"]),
            new("followup", "Schedule a post-launch review", "Sam Patel", Day(19), false, MilestoneStatus.Planned, ["launch"])
        ], [])
    ];

    private static DateOnly Day(int day) => new(2027, 2, day);
}
