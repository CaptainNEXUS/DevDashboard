# Version control

- Before starting, check the current branch and the repository state. If the branch does not match the task (for example, it is already merged), stop before writing anything, including plan documents, and propose switching to `main` or to the task's branch.
- Each task involving changes goes on its own branch, but never create a branch without authorization: propose the name and wait for approval. When the work follows the workflow, there is one branch per plan, named like the plan. The branch always comes from `main` unless the developer says otherwise, even if the work depends on another unmerged branch; in that case, warn and let the developer decide.
- If the task already has a branch, keep working on it as long as it matches that task.
- You may freely run query commands (`status`, `log`, `diff`, `branch`, `fetch`).
- `main` belongs to the developer: do not commit to `main` or run commands that modify it.
- Commit only when the developer explicitly authorizes it for that work. Finishing or verifying a task is not authorization, and an earlier authorization does not extend to later commits.
- One commit per finished task (in the workflow, one per task), never one per adjustment. The message explains what changed and why.
- Never merge anything: integration is the developer's responsibility. Hooks deny merges and rebases, and ask before commits, `push`, `pull`, `reset`, `cherry-pick` and creating or deleting branches.
- The developer writes the PR description. Do not write it or offer to write it; if asked what changed, answer in the conversation.
