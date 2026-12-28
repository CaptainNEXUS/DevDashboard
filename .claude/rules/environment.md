# Development environment

- Ask before starting a development server or the application for testing. A hook asks before `dotnet run` and adds the rules for stopping it.
- Stop the other processes you started once they are no longer needed.
- Ask for authorization before installing, updating or removing dependencies, and before modifying `.env` files. Hooks enforce both.
- Before removing a dependency, prove that it is unused: record the typecheck result as a baseline, remove it and compare. Reasoning about the configuration is not sufficient evidence.
- You may modify other configuration files when the task requires it, but report what you changed and why.
- Use the package managers and commands established by the project.
