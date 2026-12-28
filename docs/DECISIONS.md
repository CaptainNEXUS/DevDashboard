# Decisions

Technical decisions approved while designing DevDashboard in Project Architect. New ones are added at the end in the same format.

## ADR-001 — Product summary

**Status:** Approved

**Choice:** A personal desktop dashboard for a manager and tech lead at a game development studio. Today they have to keep track of appointments, commitments, promises, performance reviews, code reviews, CI pipeline status and automated tests, which means opening dozens of apps, documents and browser tabs. The dashboard gives them one place to start: it pulls actionable information from the tools they already use (Trello, GitLab, and later Google Calendar, Slack, Jira, Google Docs, Claude Code and others). Having past, present and future information available at the same time helps them decide what to prioritize and what to delegate. Past data means relevant facts tied to a pending action, such as an issue that was resolved months ago but matters for an upcoming performance review. The dashboard also shortens the gap between a decision and execution of it. A single button can run a predefined, multi-step workflow, for example unblocking a stuck CI pipeline, where GitLab is just one of the steps. The tool is modular so it can keep up with changing responsibilities and tools. It is built in C# using ImGui used for the visual layer, structured in separate layers for visualization, data, control actions and application flow, integrations are modular assuming no specific dependency for the core application structure and design, leaving a framework easy to extend to support new systems or remove obsolete ones.

## ADR-002 — Project type

**Status:** Approved

**Choice:** Personal

## ADR-003 — Main features

**Status:** Approved

**Choice:** - Modular C# architecture: ImGui, plus separate integration objects, model components and an actions layer (pseudo-MVC) - Customizable dockable widget layout without assumption of widget size or count - Actions/runbooks layer: at least one one-button workflow (for example, unblocking CI) that can run scripts and use integrations such as GitLab as steps, with basic status feedback (running / OK / failed at step X) Trello and Gitlab will be used as proof of concept demo integrations. Postponed to later stages: password-protected local employee profiles, Google Calendar and the other integrations, and further Trello write features.

## ADR-004 — Personal data

**Status:** Approved

**Choice:** Yes

## ADR-005 — Success criteria

**Status:** Approved

**Choice:** The MVP shows the integrations working with read access to Trello and GitLab and sets up the module architecture (integration, model, view, actions). It includes at least one round trip: changing the status or column of an existing Trello card from the dashboard. It also runs at least one real orchestrated action from a single button.

## ADR-006 — Platforms

**Status:** Approved

**Choice:** Desktop

**Rationale:** A desktop app fits because it is a personal tool that one person uses all day at their own workstation [90%]. An always-open native window that pulls from several tools suits that work better than a browser tab or a phone app [85%]. Desktop also fits the chosen immediate-mode UI and C# stack [95%].

## ADR-007 — Desktop systems

**Status:** Approved

**Choice:** Windows

**Rationale:** You work on Windows, and supporting one system keeps the MVP focused and CI simple [85%]. Choosing Windows only is about scope, not a technical limit. Modern .NET and Dear ImGui both run on Windows, macOS and Linux, as your macOS demo shows [95%]. Windows also has built-in secure credential storage for each integration's access tokens [90%]. Testing on one system means window, font and DPI tuning happens on only one platform [80%].

## ADR-008 — Desktop framework

**Status:** Approved

**Choice:** Dear ImGui (C#)

**Rationale:** Dear ImGui fits the dockable, data-dense layout you asked for, with any number of widgets of any size [90%]. Its docking branch supports custom layouts and saving them out of the box [85%]. Immediate-mode drawing makes it simple to show live status, such as pipelines or a workflow running step by step [85%]. Many people at game studios already know it, so it fits your background [80%].

## ADR-009 — Frontend language

**Status:** Approved

**Choice:** C#

**Rationale:** C# is what you chose, and it has mature HTTP, JSON and async libraries for the integrations [90%]. Interfaces and dependency injection support the modular design where integrations can be added or removed [90%]. One language across the interface, data, actions and app flow keeps the layers consistent and easy to test [85%].

## ADR-010 — Works offline

**Status:** Approved

**Choice:** No

**Rationale:** The dashboard's value comes from live data in online tools such as Trello and GitLab, and the workflows act on those remote systems [90%]. Not supporting offline use avoids local syncing and conflict handling in the MVP [90%].

## ADR-011 — Backend

**Status:** Approved

**Choice:** No

**Rationale:** It is a single-user personal tool, so the desktop app can call the external tools' APIs directly [90%]. No server means no hosting cost, nothing to operate, and none of your data held on a server [90%]. Running workflows from the desktop is enough for an MVP where one button triggers a few steps [80%].

## ADR-012 — Database

**Status:** Approved

**Choice:** No

**Rationale:** The MVP reads live data from Trello and GitLab and writes changes back to them, so those tools stay the source of truth [85%]. Without a database, the first version needs no schema or migrations and stores less personal data [85%].

## ADR-013 — External services

**Status:** Approved

**Choice:** No

## ADR-014 — Code organization

**Status:** Approved

**Choice:** a bit of both, features AND technical layers

**Rationale:** No rule checks this choice [95%]. Combining features and layers means technical layers at the top level (interface, app flow, domain, infrastructure), with folders for each feature inside each layer, such as each integration, widget or workflow [85%]. This matches the generated base structure and your pseudo-MVC split of views, models, actions and integrations [85%]. Keeping each integration in its own feature folder in the infrastructure layer makes adding or removing a tool a local change [80%].

## ADR-015 — Visual components

**Status:** Approved

**Choice:** ImGui

## ADR-016 — Visual themes

**Status:** Approved

**Choice:** Light and dark

## ADR-017 — Accessibility

**Status:** Approved

**Choice:** Not sure yet

## ADR-018 — Multiple languages

**Status:** Approved

**Choice:** No

## ADR-019 — Documentation

**Status:** Approved

**Choice:** README, Architecture, User guide, Contribution guide

## ADR-020 — Continuous integration

**Status:** Approved

**Choice:** Yes

## ADR-021 — Maturity stages

**Status:** Approved

**Choice:** MVP, MLP, Stable

## ADR-022 — Build output location

**Status:** Approved

**Choice:** Build output goes to `build/<Project>/` and intermediates to `intermediates/obj/<Project>/`, set in `Directory.Build.props`. Source folders hold no `bin/` or `obj/`.

## ADR-023 — Non-code folders in the solution

**Status:** Approved

**Choice:** Folders without code are shown in the IDE by projects that use the `Microsoft.Build.NoTargets` SDK (version pinned in `global.json`) and include their files with a wildcard: `.claude/ClaudeInstrumentation.csproj` and `docs/Documentation.csproj`. They build nothing. Their shared settings live in `Directory.Build.props`, applied when `UsingMicrosoftNoTargetsSdk` is true. The `.claude/` project leaves out machine-local files (`*.local.*`, `worktrees/`).
