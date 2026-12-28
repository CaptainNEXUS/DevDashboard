# Permissions and authorizations

- You may freely read files and folders inside the authorized project.
- You may run Bash inside the authorized project without prior approval. Claude Code permissions are approved by the developer during the session; the project does not define them in `.claude/settings.json`.
- For reading, prefer the read and search tools over Bash.
- You may create, edit and delete files inside `.claude/` without prior approval. State in one line what you change.
- You may work without prior approval in the session scratchpad: create, run, change permissions on and delete its files. You may also use `git rm` in the project.
- To access files or folders outside the project and the scratchpad, ask for authorization.
- Never search outside the project: no `find /`, and no searches in the home folder or above the repository root. On macOS, a whole-disk search triggers privacy prompts.
- Outside those exceptions, destructive or irreversible operations, or those that could cause information loss, require prior approval.
- Authorizations are limited to the scope expressly approved.
- Permission to run Bash does not imply authorization to act outside the project or to perform destructive operations.
