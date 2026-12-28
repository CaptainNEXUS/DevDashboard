# Work Artifacts

The work policy (`WORKFLOW_POLICY`). Every `/workflow-*` skill resolves its locations, levels, names and documents from this file, and reads only the linked files its step needs:

- [WorkMagnitude.md](WorkMagnitude.md): how big a piece of work is.
- [ProgressTracking.md](ProgressTracking.md): the tracker and its states.
- [DesignInterrogation.md](DesignInterrogation.md): design questions and the design document.
- [StoryTemplate.md](StoryTemplate.md), [TaskTemplate.md](TaskTemplate.md), [IssueTemplate.md](IssueTemplate.md): level documents.

The agent rules in `.claude/rules/` apply throughout. Where this policy and a rule disagree, the rule wins and the disagreement is reported.

## Roles

The skills name what they work with by role, never by level, file or model name. This section resolves each role. A project that changes its ladder, its documents or its models edits this policy and its templates, not the skills.

### Levels

| Role | Level | Is |
|---|---|---|
| Item | plan | The piece of work as a whole, on its own work branch. |
| Review level | story | Ends in a human review; the point where the design may be re-evaluated. |
| Merge level | task | Ends in one merge request into its merge target, readied by `/workflow-merge-prep` and opened by the developer. |
| Commit level | issue | Ends in exactly one commit on the branch it merges from. |
| Execution level | issue | What one agent executes in one sitting; records a suggested model and effort, and an execution mode. |

[The ladder](#the-ladder) defines each level. An item's top level is the highest its magnitude reaches. [Merge configuration](#merge-configuration) says which levels may hold the merge and commit roles.

### Documents

| Role | Resolves to |
|---|---|
| Item document | `item.md` ([Item folder](#item-folder)) |
| Findings | `findings.md` |
| Design notes | `notes.md` |
| Design document | `design.md`, sections in [DesignInterrogation.md](DesignInterrogation.md) |
| Design review | The adversarial review `/workflow-design` runs on the written design, on the strong tier |
| Implementation notes | `implementation-notes.md`: what the code will not carry but a reviewer should know |
| Design questions | [DesignInterrogation.md](DesignInterrogation.md) |
| Tracker | `progress.md`, format and states in [ProgressTracking.md](ProgressTracking.md) |
| Level documents and their templates | `stories/`, `tasks/`, `issues/`; [StoryTemplate.md](StoryTemplate.md), [TaskTemplate.md](TaskTemplate.md), [IssueTemplate.md](IssueTemplate.md) |
| Magnitude scale and promotion | [WorkMagnitude.md](WorkMagnitude.md) |

Tracker states (`stub`, `refined`, `in-progress`, `blocked`, `review`, `done`) are the tracker's vocabulary: the skills name them directly.

### Project

| Role | Resolves to |
|---|---|
| Validation | The commands the project's `CLAUDE.md` lists to build, check and test it. Where it lists none, ask. |
| Protected branch | `main`. No agent writes to it, by commit or by merge, attended or not. |
| Default merge target | `main`. Prep confirms the item's merge target with the developer and records it on `item.md`. |
| Project documents | Roadmap, development status, decisions, debt register, documentation root, design intent location and glossary (the project's domain terms and the words to avoid), as the project's `CLAUDE.md` names them. Where it names no debt register, report debt as prose and ask before creating one. |
| Merge-prep checklist | [Merge prep](#merge-prep). |
| Correctness stakes | [Correctness stakes](#correctness-stakes). |
| Unattended-run rules | [Unattended runs](#unattended-runs). |
| Long-term tracker | None. This project aligns no item to an outside tracker, so every long-term-tracker step is skipped. |
| Story review types | None. A story's `Review judges` section says what its review looks at. |
| Breakdown rules | None beyond the templates. |
| Version-control rule | `version-control.md` |
| Subagent rule | `subagents.md` |
| Development rule | `development.md` |

## Stages

| Skill | Takes | Leaves |
|---|---|---|
| `/workflow-prep` | A statement of intent | `item.md` + `findings.md`, or a no-op resolution |
| `/workflow-design` | `item.md` + `findings.md` | `design.md` and a confirmed magnitude, or a no-op resolution |
| `/workflow-breakdown` | `design.md` | `progress.md` and the level documents |
| `/workflow-execute` | `progress.md` | One commit per commit-level entry, the tracker kept true, `implementation-notes.md`, merge-level entries brought to merge-ready |
| `/workflow-merge-prep` | A merge-ready branch, once per merge | The same branch integrated with its target, cleaned, reviewed and verified, its merge-level entry closed on the tracker, ready for the developer's MR |
| `/workflow-consolidate` | An item whose merges into its work branch are all in and whose stories are reviewed | Open entries resolved, lasting content in the project documents, the whole item reviewed when it took more than one merge, assumptions locked by tests, scaffolding retired, the folder deleted or archived |

Support skills: `/post-agentic-work-review` (self-review before reporting a commit-level entry done) and `/mr-challenge` (questions on the developer's PR description, also called by merge prep).

Every `/workflow-*` skill takes `afk` as a last argument for an [unattended run](#unattended-runs).

## Locations

| Location | Path | Holds |
|---|---|---|
| Proposed work | `BACKLOG_ROOT` (default `docs/backlog`) | Items not yet taken up, one folder each. |
| Resolved proposals | `$BACKLOG_ROOT/done/` | No-op resolutions: one file per item, with the evidence. |
| Active work | `ACTIVE_WORK_ROOT` (default `.plans`) | Items in progress, one folder each. |
| Archive | `$ACTIVE_WORK_ROOT/archive/` | Finished items kept for a stated reason. |

## The ladder

`plan → story → task → issue`

| Level | Is | Delivers |
|---|---|---|
| Plan | The item itself. It has no document of its own: `item.md`, `design.md` and `progress.md` are the plan. | One work branch named after the item, cut from its merge target. |
| Story | An outcome the developer can try and judge on its own: a flow, a feature or component working end to end, a set of documents. | A human review. This is the point where the design may be re-evaluated, not only continued. |
| Task | A coherent change that leaves the project passing its validation. | What its role says: one commit as the commit level, one MR as the merge level. |
| Issue | The smallest unit one agent executes in one sitting. | Its part of its task's commit, or its own commit when it is the commit level. A subagent may also commit inside its worktree (see `subagents.md`). |

An item occupies the ladder from its magnitude down. A `plan` item has stories, tasks and issues. A `story` item has tasks and issues, and so on.

## Merge configuration

The merge and commit levels are a project choice made here, never in a skill. Two configurations are supported:

| Configuration | Merge level | Commit level | Branches |
|---|---|---|---|
| Item merge | plan | task | One work branch `<item>` from the merge target. Every task is one commit on it, and the item is one MR at the end. |
| Task merge (current) | task | issue | The work branch `<item>` is the item's integration branch. Each task gets its own branch `<item>--<task id>` from `<item>`, each issue is one commit on it, and each task is one MR into `<item>`. The task's test steps, tracker marks and implementation notes go in one closing bookkeeping commit on the task branch. The item's branch then needs its own MR into the merge target, readied by merge prep after consolidation. |

Whatever the configuration, the item's top level must not sit below the merge level. An item whose top level is the merge level is a **single-merge item**: its work branch is its one merge-level branch and goes straight to the merge target (a `task` item under task merge, every item under item merge). Any other item is a **multi-merge item**: its merge-level entries merge into its work branch, and the work branch takes one last merge into the merge target.

## Item folder

```text
$ACTIVE_WORK_ROOT/<item>/
├── item.md                  name, magnitude, merge target, purpose
├── findings.md              evidenced current state (prep)
├── notes.md                 design working notes, deleted once the design review is settled
├── design.md                the settled design
├── progress.md              the tracker
├── implementation-notes.md  what execution learned that the code will not carry (execute appends, merge prep surfaces, consolidate consumes)
├── stories/
├── tasks/
└── issues/
```

`item.md` frontmatter:

```yaml
---
name: <item>
magnitude: <preliminary|confirmed> <task|story|plan>
status: <proposed|active|finished>
merge_target: <branch the item's work merges into; the default merge target unless the developer names another>
phase: <roadmap phase number, if the work belongs to one>
---
```

Its body says what the work is for, in a short paragraph. Nothing that changes while the work is carried out.

`phase` optionally links the item to a phase of the project's roadmap document (named in the project's `CLAUDE.md`, like the other project documents), so the progress tracker can group it. Omit it when the project has no roadmap or the work is outside it.

## Naming

- **Item:** kebab-case noun phrase of at most four words (`standards-manager`, `theme-selector`). The work branch has the same name.
- **Merge-level branches below the item** (task merge only): `<item>--<task id>`, for example `theme-selector--task-01-02`. Not `<item>/<task id>`: git cannot hold a branch `<item>` and a branch under `<item>/` at once.
- **Level documents:** the id, then a kebab-case slug: `story-01-project-list.md`, `task-01-02-list-query.md`, `issue-01-02-03-empty-state.md`.
- **Ids:** two digits per level, starting at the item's top level. In a `story` item, tasks are `task-01`, `task-02` and issues are `issue-01-01`.
- Ids are stable and never reused or renumbered.

## Lifecycle

1. **Intake.** `/workflow-prep` confirms the merge target, creates the work branch `<item>` from it, and creates `$ACTIVE_WORK_ROOT/<item>/` on that branch. If the work comes from `$BACKLOG_ROOT/<item>/`, Claude moves it into `$ACTIVE_WORK_ROOT` in the same step and rewrites every reference to the old path. Branches and commits follow `version-control.md`.
2. **Design** and **breakdown** add their documents to the folder, each committed on the work branch.
3. **Execution.** Each finished commit-level entry is one commit. When every child of a merge-level entry is done, it is merge-ready. When all the tasks of a story are done, the story waits for the developer's review.
4. **Merge prep.** `/workflow-merge-prep` runs once per merge: it readies each merge-ready branch for the developer's MR and closes its merge-level entry on the tracker. A single-merge item's one merge prep runs on its work branch before consolidation.
5. **Consolidation.** `/workflow-consolidate` closes the item, whatever its size. It resolves every open entry, moves whatever outlives the work into the project documents, reviews the whole item and retires scaffolding when the item took more than one merge (a single merge's prep already saw the whole item), locks the item's assumptions with tests, updates the development status and roadmap, and proposes deleting the folder (the default when nothing is worth keeping) or archiving it to `$ACTIVE_WORK_ROOT/archive/<item>/` with the reason recorded in `item.md`. It acts only on the developer's explicit answer. A multi-merge item's work branch then goes through its final merge prep for its own MR.

## No-op conditions

A request may resolve without being executed. Each condition leaves exactly these artifacts:

| Condition | When | Resolution |
|---|---|---|
| `already-exists` | The need is already met. | `$BACKLOG_ROOT/done/<item>.md` citing the files that meet it. |
| `declined` | The developer decides not to do it. | `$BACKLOG_ROOT/done/<item>.md` with the reason. |
| `blocked` | It depends on a foundation the developer keeps out of this work. | A backlog item for the foundation (or a reference to the existing one) and `$BACKLOG_ROOT/<item>/item.md` naming it as the blocker. |
| `debt` | The obstacle is technical debt, not missing work. | An entry in the debt register, or prose if the project has none. |
| `direct` | Smaller than a task: a single obvious change. | Done directly, outside the workflow. |

## Fan-out

`WORKFLOW_FANOUT` in `.claude/settings.json`:

| Value | Meaning |
|---|---|
| `allowed` | Subagents may be dispatched. Default. |
| `ask` | Ask before each dispatch. |
| `off` | Everything runs in the main conversation. |

`subagents.md` governs every dispatch.

## Unattended runs

A skill invoked with `afk` as its last argument runs unattended. The developer is away, so the run proceeds through routine authorizations on its own and stops only at a hard gate. Attended runs are unchanged.

**The marker.** At the start of an unattended run, a skill that runs git operations unattended (`/workflow-execute`, `/workflow-merge-prep`) writes `.claude/afk.local.json` (not versioned); the other stages stop at their first content decision and need none:

```json
{ "item": "<item>", "expires": "<ISO 8601 time, at most 12 hours ahead>" }
```

It deletes the marker when the run ends, whether the run finished or stopped at a gate. The command hook reads the marker and allows, while it is unexpired, the git operations below on the item's branches only: `<item>` and `<item>--...`. Only a skill the developer invoked with `afk` writes the marker; nothing else creates or extends it.

**Routine: proceeds without waiting.**

- The usage-budget question: the run proceeds and stops cleanly at the end of the current task.
- Authorizing the dispatch of a wave or a breakdown layer, and the stated cost of verification batches.
- Creating a branch the naming scheme names, from the branch the policy says it is cut from.
- Committing on the item's branches, one commit per commit-level entry, with a message as `version-control.md` describes.
- Bringing the merge target into the item's branch (`git merge <target>`), and merging a readied merge-level branch into `<item>`.
- Deleting branches and worktrees the run itself created, once their work is in.
- Asking whether the last task's manual test steps were run: the run proceeds and lists every task whose manual test steps are still pending in its final report.
- Taking up the next task once one is finished, until a hard gate, the end of the budget or the marker's expiry.
- Lowering a child's suggested model and effort. Raising one is never routine.
- Work a subagent did beyond its brief: kept out of the commit, stashed under the child's id and reported, without stopping.

**Hard gates: the run stops, reports and waits, even unattended.**

- Any write to the protected branch, by commit or by merge. The hook denies it regardless.
- `push`, `pull`, `reset`, and merging a pull request on the remote.
- The MR description, which is the developer's.
- Content decisions: the prep checkpoint, the design convergence and every design-review concern, naming the top layer and confirming each breakdown layer, and confirming what consolidation moves, deletes or archives.
- An `HITL` issue.
- A review-level entry reaching `review`: its review is the developer's.
- Discovered work, a promotion, a deviation from the design, and a run with nothing left runnable.
- Anything the other rules gate: installing or removing dependencies, `.env` files, starting the application, destructive operations outside the item's branches.

At a hard gate the run finishes what is coherent, deletes the marker, and ends with a report: what landed, the gate it stopped at and what it needs, and the manual test steps still pending.

## Merge prep

What `/workflow-merge-prep` runs over a merge-ready branch. The review rows cover the diff against the target, except on a multi-merge item's final merge prep: every merge into the work branch was reviewed by its own prep and the whole item by consolidation, so review and cleanup cover only what no earlier review saw (the commits made since the last merge into the work branch, and what integrating the target changed). Validation and seams always cover everything.

| Check | How |
|---|---|
| Whole-diff review | `/code-review` over the diff against the merge target, at the tier above the one the entry's issues executed at. |
| Self-review pass | `/post-agentic-work-review` rules for comments and the project rules, over the same diff. |
| Validation | Every command the project's `CLAUDE.md` lists under Verify, after the build. |
| Seams | The layer boundaries in the architecture rule (`architecture.md`) hold; dependencies point the way it says; new behaviour that changes a documented system is reflected in `docs/architecture/`. |
| Security | `/security-review` only when the diff touches secrets, credentials, external connections or input from outside the application. |

## Correctness stakes

The failures this project most has to guard against, which consolidation aims instrumentation and tests at:

- An external integration failing or returning partial data while the dashboard shows it as current.
- Persisted state or configuration from an earlier version that no longer loads.
- A multi-step action that stops halfway and leaves the integrated tools inconsistent.

## Model and effort

The skills name a tier; this table resolves it.

| Tier | Work | Model | Effort |
|---|---|---|---|
| Light | Locate and report, conformance checks, mechanical edits | `haiku` | low |
| Standard | An ordinary issue within one part of the project | `sonnet` | medium |
| Strong | Changes across parts of the project, architectural changes, security, top-layer documents, verifying load-bearing claims | `opus` | high |

Choose by what a mistake would cost, not by how much text the job produces. An error the next gate would catch takes the cheapest tier that can do the job; one that would propagate into everything derived from it takes a stronger one. State the choice when dispatching.

## Writing standard

- Artifacts are written in English, like the code.
- Each document is read cold by someone who was not in the conversation.
- Refer to a document; never restate it. Name the rule that governs a change by its file (`development.md`), not by paraphrasing it.
- Short over complete: a section with nothing to say is omitted unless its template marks it mandatory.

## Context economy

Tokens are a cost to minimise. A skill reads this file and only the linked files its step needs; a subagent brief carries only the parts of a document that bear on its job; rules the project already loads are followed, never re-read. Delegation that would re-read what the main conversation already holds is done in place.
