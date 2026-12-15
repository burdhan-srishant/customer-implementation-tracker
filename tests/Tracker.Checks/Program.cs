using Tracker.Core;

var day = new DateOnly(2027, 2, 9);
var required = new Milestone("gate", "Test", "QA Lead", day, true, MilestoneStatus.Planned, []);
var prerequisite = new Milestone("prep", "Prepare", "Delivery Lead", day.AddDays(1), false, MilestoneStatus.Planned, []);
var optional = new Milestone("later", "Review", "Analyst", day.AddDays(-2), false, MilestoneStatus.Planned, []);
Implementation Plan(Milestone[] milestones, Blocker[]? blockers = null, DateOnly? launch = null) =>
    new("test", "Synthetic tester", "Test plan", launch ?? day.AddDays(3), milestones, blockers ?? []);

var checks = new (string Description, Action Check)[]
{
    ("Demo covers blocked, on track and ready", () =>
        Equal("Blocked,OnTrack,Ready", string.Join(',', DemoScenarios.Create().Select(p => LaunchPolicy.Assess(p, day).Readiness)))),
    ("Due today is not overdue", () =>
        Equal(LaunchReadiness.OnTrack, LaunchPolicy.Assess(Plan([required]), day).Readiness)),
    ("Overdue launch gates are at risk", () =>
        Equal(LaunchReadiness.AtRisk, LaunchPolicy.Assess(Plan([required with { DueDate = day.AddDays(-1) }]), day).Readiness)),
    ("Incomplete work on launch day is at risk", () =>
        Equal(LaunchReadiness.AtRisk, LaunchPolicy.Assess(Plan([required], launch: day), day).Readiness)),
    ("Open blocker takes precedence even after milestone completion", () =>
        Equal(LaunchReadiness.Blocked, LaunchPolicy.Assess(Plan([required with { Status = MilestoneStatus.Complete }],
            [new("risk", "gate", "Still open", "QA Lead", false)]), day).Readiness)),
    ("Resolved blockers do not prevent readiness", () =>
        Equal(LaunchReadiness.Ready, LaunchPolicy.Assess(Plan([required with { Status = MilestoneStatus.Complete }],
            [new("risk", "gate", "Resolved", "QA Lead", true)]), day).Readiness)),
    ("Optional past-due blocked work does not prevent readiness", () =>
        Equal(LaunchReadiness.Ready, LaunchPolicy.Assess(Plan([required with { Status = MilestoneStatus.Complete }, optional],
            [new("risk", "later", "Optional", "Analyst", false)]), day).Readiness)),
    ("A launch dependency becomes a gate and leads the next actions", () =>
    {
        var result = LaunchPolicy.Assess(Plan([required with { DependsOn = ["prep"] }, prerequisite, optional]), day);
        Equal(2, result.TotalRequired);
        Equal("prep,later", string.Join(',', result.Actionable.Select(m => m.Id)));
    }),
    ("A blocker on a launch dependency prevents launch and dependent actions", () =>
    {
        var result = LaunchPolicy.Assess(Plan([required with { DependsOn = ["prep"] },
            prerequisite with { Status = MilestoneStatus.Complete }],
            [new("risk", "prep", "Reopened dependency", "Delivery Lead", false)]), day);
        Equal(LaunchReadiness.Blocked, result.Readiness);
        Equal(0, result.Actionable.Count);
    }),
    ("Reopened blockers also stop actions downstream of completed intermediates", () =>
    {
        var intermediate = new Milestone("review", "Review", "QA Lead", day, false, MilestoneStatus.Complete, ["prep"]);
        var result = LaunchPolicy.Assess(Plan([required with { DependsOn = ["review"] }, intermediate,
            prerequisite with { Status = MilestoneStatus.Complete }],
            [new("risk", "prep", "Reopened dependency", "Delivery Lead", false)]), day);
        Equal(LaunchReadiness.Blocked, result.Readiness);
        Equal(0, result.Actionable.Count);
    }),
    ("Unknown dependency is rejected", () =>
        Reject(() => LaunchPolicy.Assess(Plan([required with { DependsOn = ["missing"] }]), day))),
    ("A dependency cycle is rejected", () =>
        Reject(() => LaunchPolicy.Assess(Plan([required with { DependsOn = ["prep"] }, prerequisite with { DependsOn = ["gate"] }]), day))),
    ("Completing a blocked sequence out of order is rejected", () =>
        Reject(() => LaunchPolicy.Assess(Plan([required with { Status = MilestoneStatus.Complete, DependsOn = ["prep"] }, prerequisite]), day))),
    ("Unknown blocker target is rejected", () =>
        Reject(() => LaunchPolicy.Assess(Plan([required], [new("risk", "missing", "Invalid", "QA Lead", false)]), day)))
};

foreach (var (description, check) in checks)
{
    check();
    Console.WriteLine($"PASS {description}");
}
Console.WriteLine($"{checks.Length} readiness checks passed.");

static void Equal<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"Expected {expected}; got {actual}.");
}

static void Reject(Action action)
{
    try { action(); }
    catch (ArgumentException) { return; }
    throw new InvalidOperationException("Invalid implementation was accepted.");
}
