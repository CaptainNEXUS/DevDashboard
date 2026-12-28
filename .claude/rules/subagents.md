# Subagents

- Choose the cheapest model that does the job well: the smallest for searches and mechanical tasks, the middle one for implementation and the largest for design, architecture and review.
- Subagents work on the current branch or, when isolating them is worthwhile (for example, to execute issues in parallel), in their own worktree.
- Inside its worktree, a subagent may commit without asking for authorization. The commit rules in `version-control.md` apply to the working branch, not to the worktree.
- Worktree commits are integrated into the working branch with `git cherry-pick --no-commit` and become part of the task's single commit, which follows the rules in `version-control.md`.
- When finished, always delete the worktree and its branch, whether it went well or not, and check with `git worktree list` and `git branch` that nothing is left.
- Every brief explicitly forbids searching outside the repository.
- Agree with the developer on user-facing text before launching a subagent and fix it in the brief. Do not ask the subagent to check in mid-task: its questions arrive only after it has finished.
- If a subagent does work outside its brief, describe what it did and ask whether to keep it. Do not revert it on your own.
- Do not launch subagents when little usage budget remains: work in the main conversation or launch a single one. An interrupted subagent loses everything it read.
