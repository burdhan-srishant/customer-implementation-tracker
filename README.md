# Customer Implementation Tracker

A C# portfolio project for answering a practical onboarding question: **what still has to happen before this customer can go live?**

The core model tracks customer milestones, named owners, dependencies, target dates and blockers. It determines whether a launch is blocked, at risk, on track or ready and sorts work that can move forward. A prerequisite of a required milestone counts toward launch readiness. A milestone due today is not overdue, but a launch due today with unfinished gates is at risk.

The three fictional customer scenarios use a fixed February 9, 2027 snapshot so their results remain reproducible.

## Run the checks

With the .NET 10 SDK:

```sh
dotnet run --project tests/Tracker.Checks
```

The dependency-free console suite checks the precedence of launch rules, due-date boundaries, optional work, prerequisite chains and invalid plans.

## Run the browser demo

With the .NET 10 SDK, from the repository root:

```sh
dotnet run --project src/Tracker.Browser
```

Open the local URL printed by the development server. The Blazor WebAssembly UI
runs the same C# readiness policy used by the console checks. Switch between
the three fictional customers to compare milestone paths and open blockers.

To test the static output locally, publish with
`dotnet publish src/Tracker.Browser -c Release -o artifacts/browser` and
serve `artifacts/browser/wwwroot` over HTTP. With Playwright and Chromium
installed locally, run `node tests/browser/smoke.mjs`. Set
`TRACKER_DEMO_URL` if serving at a URL other than `http://127.0.0.1:8737/`.

## Try a launch recovery

Open **Northstar Clinics**, resolve the identity role-mapping blocker, then
complete single sign-on. The launch moves from **Blocked** to **At risk**
until the overdue milestone is complete, and customer acceptance testing
becomes actionable. The status map keeps every stop visible when the details
are filtered. Each customer's changes stay separate until you reload;
**Reset this customer** returns just that customer to its starting state.

## What the demo checks

- `Tracker.Core` evaluates the plan and applies edits; `Tracker.Browser` renders the result in WebAssembly. Both use the same policy.
- Browser checks at 1,280, 375 and 320 pixels cover scenario switching, filtering, a blocked-to-on-track recovery, and keyboard focus after actions remove their buttons.
- The launch assessment is based on the scenario's fixed date. This is a fictional worksheet, with no customer integrations, server, shared editing, or account.

## Publish on GitHub Pages

The Pages workflow runs the readiness checks and publishes the static Blazor
output on pushes to `main` and when run manually. In the repository's
**Settings → Pages**, choose **GitHub Actions** as the source, then check
**Actions → Publish tracker to GitHub Pages** for the deployment result.
The app uses relative asset paths so it can load at a project-site subpath.
