# Overview

Parts, structure and modules of the project.

## Decisions

| Topic | Choice |
|---|---|
| Product summary | A personal desktop dashboard for a manager and tech lead at a game development studio. Today they have to keep track of appointments, commitments, promises, performance reviews, code reviews, CI pipeline status and automated tests, which means opening dozens of apps, documents and browser tabs. The dashboard gives them one place to start: it pulls actionable information from the tools they already use (Trello, GitLab, and later Google Calendar, Slack, Jira, Google Docs, Claude Code and others). Having past, present and future information available at the same time helps them decide what to prioritize and what to delegate. Past data means relevant facts tied to a pending action, such as an issue that was resolved months ago but matters for an upcoming performance review. The dashboard also shortens the gap between a decision and execution of it. A single button can run a predefined, multi-step workflow, for example unblocking a stuck CI pipeline, where GitLab is just one of the steps. The tool is modular so it can keep up with changing responsibilities and tools. It is built in C# using ImGui used for the visual layer, structured in separate layers for visualization, data, control actions and application flow, integrations are modular assuming no specific dependency for the core application structure and design, leaving a framework easy to extend to support new systems or remove obsolete ones. |
| Project type | Personal |
| Main features | - Modular C# architecture: ImGui, plus separate integration objects, model components and an actions layer (pseudo-MVC) - Customizable dockable widget layout without assumption of widget size or count - Actions/runbooks layer: at least one one-button workflow (for example, unblocking CI) that can run scripts and use integrations such as GitLab as steps, with basic status feedback (running / OK / failed at step X) Trello and Gitlab will be used as proof of concept demo integrations. Postponed to later stages: password-protected local employee profiles, Google Calendar and the other integrations, and further Trello write features. |
| Success criteria | The MVP shows the integrations working with read access to Trello and GitLab and sets up the module architecture (integration, model, view, actions). It includes at least one round trip: changing the status or column of an existing Trello card from the dashboard. It also runs at least one real orchestrated action from a single button. |
| Platforms | Desktop |
| Desktop systems | Windows |

## Parts

| Part | Path |
|---|---|
| Desktop | `./` |

## Modules

### dashboard-layout

- **DockspaceHost:** Hosts the main ImGui dockspace where widgets can be docked, resized and arranged freely.
- **LayoutMenu:** Offers menu commands to save, load and reset the dashboard layout.
- **DashboardLayout:** Describes the open widget instances and their docking arrangement without assuming widget size or count.
- **LayoutService:** Applies, saves and restores dashboard layouts through a layout storage contract.
- **FileLayoutStore:** Reads and writes the layout and ImGui docking state to local files.

### widget-catalog

- **WidgetCatalogPanel:** Lists the available widgets and lets the user add or remove them from the dashboard.
- **IWidgetView:** Common contract every dashboard widget implements to render itself inside a dockable window.
- **WidgetRegistry:** Registers widget factories so new widgets can be plugged in without changing the core.
- **WidgetDescriptor:** Describes a widget type with its identifier, title and the integrations it needs.
- **WidgetCatalogService:** Provides the widgets that can be added, filtering out those whose integrations are disabled.

### integration-connectors

- **IIntegration:** Contract every external tool connector implements to expose its name, status and capabilities.
- **IntegrationRegistry:** Discovers, enables and disables integration modules so tools can be added or removed easily.
- **IntegrationStatus:** Represents whether a connector is disabled, connected, unauthorized or unreachable.
- **TrelloClient:** Calls the Trello REST API to read boards, lists and cards and move cards between lists.
- **GitLabClient:** Calls the GitLab REST API to read merge requests, pipelines and jobs and trigger pipeline actions.
- **ResilientHttpHandler:** Shared HTTP handler adding authentication headers, timeouts, retries and rate limit handling.
- **IntegrationsStatusPanel:** Shows each connector's connection status and lets the user test the connection.

### task-boards

- **TaskBoardWidget:** Shows Trello cards grouped by list and lets the user move a card to another list.
- **TaskCard:** Represents a task card with its title, list, labels, members and due date.
- **TaskBoard:** Represents a board with its ordered lists and the rules for valid card moves.
- **ITaskBoardSource:** Contract for reading boards and cards and changing a card's list in a task tool.
- **LoadTaskBoard:** Use case that fetches a board with its lists and cards for display.
- **MoveTaskCard:** Use case that validates and sends a card move, then refreshes the card state.
- **TrelloTaskBoardSource:** Implements the task board contract by mapping Trello data to task cards and boards.

### code-review-tracking

- **CodeReviewWidget:** Lists merge requests waiting for the user's review or action, with age and status.
- **MergeRequest:** Represents a merge request with author, reviewers, approvals, age and pipeline state.
- **ReviewAttentionPolicy:** Decides which merge requests need the user's attention and orders them by urgency.
- **ICodeReviewSource:** Contract for fetching merge requests and review assignments from a code hosting tool.
- **GetPendingReviews:** Use case that loads merge requests and applies the attention policy.
- **GitLabCodeReviewSource:** Implements the code review contract by mapping GitLab merge requests.

### ci-pipeline-monitoring

- **PipelineStatusWidget:** Shows recent pipelines, failed jobs and test results with color coded status.
- **Pipeline:** Represents a pipeline with its branch, stages, jobs, duration and overall status.
- **TestReportSummary:** Summarizes automated test results as passed, failed and skipped counts.
- **BlockedPipelineDetector:** Flags pipelines that failed or have been stuck beyond a time threshold.
- **IPipelineSource:** Contract for fetching pipelines, jobs and test reports from a CI tool.
- **MonitorPipelines:** Use case that periodically refreshes pipeline status and highlights failures.
- **GitLabPipelineSource:** Implements the pipeline contract by mapping GitLab pipelines, jobs and test reports.

### runbook-workflows

- **RunbookListWidget:** Shows available one-button workflows with a run button for each.
- **Runbook:** Defines a named workflow as an ordered list of steps with its required inputs.
- **RunbookStep:** Describes one workflow step, such as running a script or calling an integration action.
- **IStepAction:** Contract for an executable step type that integrations and scripts can provide.
- **RunbookCatalog:** Loads and validates runbook definitions and resolves their step actions.
- **FileRunbookStore:** Reads runbook definitions from local definition files.
- **ScriptStepAction:** Runs a local script or process as a workflow step and captures its exit code and output.
- **RetryPipelineStepAction:** Workflow step that retries or cancels a stuck GitLab pipeline or job.

### workflow-execution

- **WorkflowProgressPanel:** Shows live progress of running workflows: running, finished, or failed at a given step.
- **WorkflowRun:** Tracks one execution of a workflow with its state, current step and step results.
- **StepResult:** Records a step's outcome, duration and output or error message.
- **WorkflowRunner:** Executes workflow steps in order in the background, stopping at the first failure.
- **RunProgressNotifier:** Publishes run state changes so the interface can show live status safely.

### credential-management

- **CredentialsPanel:** Lets the user enter, update or remove the access key for each connected tool.
- **Credential:** Represents a stored secret for an integration without exposing its value in logs.
- **ICredentialStore:** Contract for saving, reading and deleting integration secrets.
- **CredentialService:** Use case that stores and retrieves access keys for integrations through the store contract.
- **WindowsCredentialStore:** Stores secrets in the Windows Credential Manager for the current user.

### app-settings

- **SettingsWindow:** Lets the user change preferences such as theme and integration options.
- **ThemeApplier:** Applies the light or dark ImGui style based on the chosen theme.
- **AppSettings:** Holds user preferences such as theme, refresh intervals and integration settings.
- **SettingsService:** Loads, validates, updates and saves user preferences through a settings store contract.
- **JsonSettingsStore:** Reads and writes user preferences as a local JSON file.

### commitments-tracking

- **CommitmentsWidget:** Shows appointments, promises and commitments ordered by due date with delegate options.
- **Commitment:** Represents an appointment, promise or commitment with its due date, source and owner.
- **PriorityPolicy:** Ranks commitments by urgency and importance to suggest what to do or delegate.
- **ICommitmentSource:** Contract for collecting commitments from connected tools.
- **GatherCommitments:** Use case that merges commitments from all sources and applies the priority policy.

### performance-reviews

- **PerformanceReviewWidget:** Shows upcoming performance reviews with the past events linked to each person.
- **PerformanceReview:** Represents an upcoming review of a team member with its date and linked evidence.
- **ReviewEvidence:** Represents a past event, such as a resolved issue, relevant to a review.
- **CollectReviewEvidence:** Use case that gathers past events from integrations for a team member and period.

### employee-profiles

- **EmployeeProfile:** Represents a team member's local profile with name, role and notes.
- **IEmployeeProfileStore:** Contract for saving and loading password-protected employee profiles.
- **EncryptedProfileStore:** Stores employee profiles in local files encrypted with a password-derived key.
