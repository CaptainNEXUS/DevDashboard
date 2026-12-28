---
paths:
  - "**/*.cs"
---

# C# naming

These rules replace the casing rules in `development.md` for C# code; its other naming rules still apply.

- PascalCase for types, methods, properties, events, namespaces and constants, including private constants (`ColorsKey`, not `COLORS_KEY`).
- camelCase for local variables, parameters and private fields, without an underscore prefix (`notices`, `isWritable`).
- Interfaces have no `I` prefix (`StateStore`), as in `development.md`.
- The React exceptions in `development.md` (UI components as nouns, hooks starting with `use`) do not apply: ImGui panels are named like any other class.
