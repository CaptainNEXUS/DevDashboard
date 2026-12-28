// Shared input, output and path helpers for the guard hooks in .claude/settings.json.

import { readFileSync } from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

export const projectRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');

export function readHookInput() {
  try {
    return JSON.parse(readFileSync(0, 'utf8'));
  } catch {
    return {};
  }
}

export function readHookContext(name) {
  return readFileSync(path.join(projectRoot, '.claude', 'hook-context', name), 'utf8').trim();
}

// decision: 'deny' | 'ask' | undefined (no permission change, context only).
export function respond(eventName, { decision, reason, context }) {
  const output = { hookEventName: eventName };
  if (decision) {
    output.permissionDecision = decision;
    output.permissionDecisionReason = reason;
  }
  if (context) output.additionalContext = context;
  process.stdout.write(JSON.stringify({ hookSpecificOutput: output }));
  process.exit(0);
}

function toComparable(filePath) {
  const normalized = filePath.replace(/\\/g, '/').replace(/\/+$/, '');
  return process.platform === 'win32' ? normalized.toLowerCase() : normalized;
}

// Resolves Git Bash (/d/...), home (~, $HOME) and relative paths. Returns null when unmappable.
export function resolveShellPath(rawPath, cwd) {
  let candidate = rawPath.replace(/^(~|\$HOME|\$env:USERPROFILE)(?=$|[\\/])/i, os.homedir());
  if (process.platform === 'win32') {
    const driveMatch = candidate.match(/^\/([a-zA-Z])(\/.*)?$/);
    if (driveMatch) candidate = `${driveMatch[1]}:${driveMatch[2] || '/'}`;
    else if (candidate.startsWith('/')) return null;
  }
  return path.resolve(cwd || projectRoot, candidate);
}

export function isInside(filePath, parentPath) {
  if (!filePath || !parentPath) return false;
  const child = toComparable(path.resolve(filePath));
  const parent = toComparable(path.resolve(parentPath));
  return child === parent || child.startsWith(`${parent}/`);
}

export function isAllowedLocation(filePath, input) {
  return (
    isInside(filePath, projectRoot) ||
    isInside(filePath, input.scratchpad_dir) ||
    isInside(filePath, path.join(os.homedir(), '.claude', 'projects'))
  );
}
