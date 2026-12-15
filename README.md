# Customer Implementation Tracker

A C# portfolio project for answering a practical onboarding question: **what still has to happen before this customer can go live?**

The core model tracks customer milestones, named owners, dependencies, target dates and blockers. It determines whether a launch is blocked, at risk, on track or ready and sorts work that can move forward. A prerequisite of a required milestone counts toward launch readiness. A milestone due today is not overdue, but a launch due today with unfinished gates is at risk.

The three fictional customer scenarios use a fixed February 9, 2027 snapshot so their results remain reproducible.

## Run the checks

With the .NET 10 SDK:

```sh
dotnet run --project tests/Tracker.Checks
```

The dependency-free console suite checks the precedence of launch rules, due-date boundaries, optional work, prerequisite chains and invalid plans. The browser workspace is the next milestone.
