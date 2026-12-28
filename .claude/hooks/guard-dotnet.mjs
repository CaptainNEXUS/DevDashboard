#!/usr/bin/env node
// Project PreToolUse hook for the .NET stack: enforces the command-output and environment rules
// on dotnet commands and on dependency edits. The kit's guard hooks cover everything else.

import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readHookInput, respondWithStrictest, splitCommandSegments } from '../tooling/hook-io.mjs';

const VERBOSE_DOTNET_COMMANDS = new Set(['build', 'test', 'format', 'publish', 'restore']);
const DEPENDENCY_FILE_PATTERN = /\.(csproj|props|targets)$/i;
const DEPENDENCY_ENTRY_PATTERN = /<Package(Reference|Version)\b/;
const DEPENDENCY_CHANGE = { decision: 'ask', reason: 'environment.md: installing, updating or removing dependencies needs authorization.' };

function loadApplicationRunRules() {
  return readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), 'application-run.md'), 'utf8').trim();
}

function checkDotnetCommand(tokens) {
  if (tokens[0].toLowerCase() !== 'dotnet') return null;
  const [, subcommand, ...args] = tokens;
  if (VERBOSE_DOTNET_COMMANDS.has(subcommand)) {
    return { decision: 'deny', reason: `project.md: run it as "node .claude/tooling/run-quiet.mjs ${tokens.join(' ')}".` };
  }
  if (subcommand === 'run') {
    return { decision: 'ask', reason: 'environment.md: starting the application needs authorization.', context: loadApplicationRunRules() };
  }
  const changesPackages = ['add', 'remove'].includes(subcommand) ? args.includes('package')
    : subcommand === 'package' && ['add', 'remove', 'update'].includes(args[0]);
  return changesPackages ? DEPENDENCY_CHANGE : null;
}

function getWrittenText(toolInput) {
  const edits = toolInput.edits || [toolInput];
  return edits.map((edit) => [edit.content, edit.old_string, edit.new_string].join('\n')).join('\n');
}

function checkDependencyEdit(toolInput) {
  const isDependencyFile = DEPENDENCY_FILE_PATTERN.test(path.basename(toolInput.file_path || ''));
  return isDependencyFile && DEPENDENCY_ENTRY_PATTERN.test(getWrittenText(toolInput)) ? DEPENDENCY_CHANGE : null;
}

const input = readHookInput();
const toolInput = input.tool_input || {};
const results = typeof toolInput.command === 'string'
  ? splitCommandSegments(toolInput.command).map(checkDotnetCommand)
  : [checkDependencyEdit(toolInput)];
respondWithStrictest('PreToolUse', results);
