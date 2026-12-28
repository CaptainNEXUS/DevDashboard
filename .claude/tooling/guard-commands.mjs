#!/usr/bin/env node
// PreToolUse hook for Bash and PowerShell: enforces the version-control and permission rules
// on the commands Claude runs.

import { execFileSync } from 'node:child_process';
import path from 'node:path';
import {
  isAllowedLocation, readHookInput, resolveShellPath, respondWithStrictest, splitCommandSegments,
} from './hook-io.mjs';

const BRANCH_QUERY_FLAGS = new Set(['--list', '-l', '-a', '--all', '-r', '--remotes', '-v', '-vv', '--verbose',
  '--show-current', '--contains', '--no-contains', '--merged', '--no-merged', '--points-at', '--format', '--sort']);
const SEARCH_COMMANDS = new Set(['find', 'rg', 'grep', 'egrep', 'ls', 'tree', 'get-childitem', 'gci', 'dir']);
const PATTERN_FIRST_COMMANDS = new Set(['grep', 'egrep', 'rg']);

function readGitArguments(tokens, cwd) {
  let index = 1;
  let gitCwd = cwd;
  while (index < tokens.length && tokens[index].startsWith('-')) {
    if (tokens[index] === '-C') gitCwd = resolveShellPath(tokens[index + 1] || '.', cwd) || cwd;
    index += ['-C', '-c'].includes(tokens[index]) ? 2 : 1;
  }
  return { subcommand: tokens[index], args: tokens.slice(index + 1), gitCwd };
}

function runGit(args, cwd) {
  try {
    return execFileSync('git', args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim();
  } catch {
    return '';
  }
}

function isSubagentWorktree(cwd) {
  const gitDir = runGit(['rev-parse', '--absolute-git-dir'], cwd);
  const commonDir = runGit(['rev-parse', '--path-format=absolute', '--git-common-dir'], cwd);
  return Boolean(gitDir && commonDir) && path.resolve(gitDir) !== path.resolve(commonDir);
}

function checkCommit(gitCwd) {
  if (isSubagentWorktree(gitCwd)) return null;
  const branch = runGit(['branch', '--show-current'], gitCwd);
  if (branch === 'main' || branch === 'master') {
    return { decision: 'deny', reason: `version-control.md: never commit to ${branch}. Stop and tell the developer.` };
  }
  return {
    decision: 'ask',
    reason: `Commit on "${branch}". version-control.md: commit only with explicit authorization for this work; an earlier authorization does not carry over.`,
  };
}

function checkBranchCommand(args) {
  if (args.some((arg) => ['-d', '-D', '--delete'].includes(arg))) {
    return { decision: 'ask', reason: 'version-control.md: deleting a branch needs authorization.' };
  }
  if (args.some((arg) => ['-m', '-M', '--move', '-c', '-C', '--copy'].includes(arg))) {
    return { decision: 'ask', reason: 'version-control.md: renaming or copying a branch needs authorization.' };
  }
  const isQuery = args.length === 0 || args.some((arg) => BRANCH_QUERY_FLAGS.has(arg.split('=')[0]));
  return isQuery ? null : { decision: 'ask', reason: 'version-control.md: never create a branch without approval of its name.' };
}

function checkGit(tokens, cwd) {
  const { subcommand, args, gitCwd } = readGitArguments(tokens, cwd);
  const ask = (reason) => ({ decision: 'ask', reason: `version-control.md: ${reason}` });
  switch (subcommand) {
    case 'merge':
      return { decision: 'deny', reason: 'version-control.md: never merge. Integration is the developer\'s job.' };
    case 'rebase':
      return args.includes('--abort') ? null
        : { decision: 'deny', reason: 'version-control.md: never rebase onto another branch. Integration is the developer\'s job.' };
    case 'commit':
      return checkCommit(gitCwd);
    case 'push':
    case 'pull':
    case 'reset':
      return ask(`"git ${subcommand}" needs authorization.`);
    case 'cherry-pick':
      return args.includes('--no-commit') || args.includes('-n') ? null
        : ask('only subagent worktree commits are integrated without asking, and with --no-commit.');
    case 'branch':
      return checkBranchCommand(args);
    case 'switch':
      return args.some((arg) => ['-c', '-C', '--create', '--force-create'].includes(arg))
        ? ask('never create a branch without approval of its name.') : null;
    case 'checkout':
      return args.some((arg) => ['-b', '-B', '--orphan'].includes(arg))
        ? ask('never create a branch without approval of its name.') : null;
    default:
      return null;
  }
}

function checkGitHub(tokens) {
  return tokens[1] === 'pr' && tokens[2] === 'merge'
    ? { decision: 'deny', reason: 'version-control.md: never merge a pull request. Integration is the developer\'s job.' }
    : null;
}

function isRecursiveSearch(tokens) {
  const command = tokens[0].toLowerCase();
  if (!SEARCH_COMMANDS.has(command)) return false;
  if (['find', 'rg', 'tree'].includes(command)) return true;
  return tokens.some((token) => /^(-[a-zA-Z]*[rR][a-zA-Z]*|--recursive|-recurse|\/s)$/i.test(token));
}

// grep and rg take the pattern as their first operand; every other operand is a path.
function getSearchPaths(tokens) {
  const operands = tokens.slice(1).filter((token) => !token.startsWith('-') && token !== '""');
  const paths = PATTERN_FIRST_COMMANDS.has(tokens[0].toLowerCase()) ? operands.slice(1) : operands;
  return paths.length > 0 ? paths : ['.'];
}

function checkSearchScope(tokens, cwd, input) {
  if (!isRecursiveSearch(tokens)) return null;
  const searchesOutside = getSearchPaths(tokens).some((token) => {
    const resolved = resolveShellPath(token, cwd);
    return !resolved || !isAllowedLocation(resolved, input);
  });
  return searchesOutside
    ? { decision: 'deny', reason: 'permissions.md: never search outside the project. Ask the developer for the location instead.' }
    : null;
}

function checkSegment(tokens, cwd, input) {
  const program = tokens[0].toLowerCase();
  if (program === 'git') return checkGit(tokens, cwd);
  if (program === 'gh') return checkGitHub(tokens);
  return checkSearchScope(tokens, cwd, input);
}

const input = readHookInput();
const command = input.tool_input?.command;
if (typeof command !== 'string') process.exit(0);

let cwd = input.cwd || process.cwd();
const results = [];
for (const tokens of splitCommandSegments(command)) {
  if (['cd', 'set-location', 'pushd'].includes(tokens[0].toLowerCase()) && tokens[1]) {
    cwd = resolveShellPath(tokens[1], cwd) || cwd;
    continue;
  }
  results.push(checkSegment(tokens, cwd, input));
}
respondWithStrictest('PreToolUse', results);
