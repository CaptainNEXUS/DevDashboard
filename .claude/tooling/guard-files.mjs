#!/usr/bin/env node
// PreToolUse hook for the file tools: enforces the permission and environment rules
// on where Claude reads, searches and writes, and on .env and dependency edits.

import path from 'node:path';
import { isAllowedLocation, readHookInput, respond } from './hook-io.mjs';

const SEARCH_TOOLS = new Set(['Glob', 'Grep']);
const WRITE_TOOLS = new Set(['Write', 'Edit', 'MultiEdit', 'NotebookEdit']);
const DEPENDENCY_FILE_PATTERN = /\.(csproj|props|targets)$/i;
const DEPENDENCY_ENTRY_PATTERN = /<Package(Reference|Version)\b/;

function getTargetPath(toolInput) {
  return toolInput.file_path || toolInput.notebook_path || toolInput.path;
}

function getWrittenText(toolInput) {
  const edits = toolInput.edits || [toolInput];
  return edits.map((edit) => [edit.content, edit.old_string, edit.new_string, edit.new_source].join('\n')).join('\n');
}

function checkLocation(toolName, targetPath, input) {
  if (isAllowedLocation(targetPath, input)) return null;
  if (SEARCH_TOOLS.has(toolName)) {
    return { decision: 'deny', reason: 'permissions.md: never search outside the project. Ask the developer for the location instead.' };
  }
  return { decision: 'ask', reason: 'permissions.md: accessing files outside the project and the scratchpad needs authorization.' };
}

function checkWrite(targetPath, toolInput) {
  const fileName = path.basename(targetPath);
  if (/^\.env/i.test(fileName) && fileName.toLowerCase() !== '.env.example') {
    return { decision: 'ask', reason: 'environment.md: modifying .env files needs authorization.' };
  }
  if (DEPENDENCY_FILE_PATTERN.test(fileName) && DEPENDENCY_ENTRY_PATTERN.test(getWrittenText(toolInput))) {
    return { decision: 'ask', reason: 'environment.md: installing, updating or removing dependencies needs authorization.' };
  }
  return null;
}

const input = readHookInput();
const toolInput = input.tool_input || {};
const rawPath = getTargetPath(toolInput);
if (!rawPath) process.exit(0);

const targetPath = path.resolve(input.cwd || process.cwd(), rawPath);
const result = checkLocation(input.tool_name, targetPath, input)
  || (WRITE_TOOLS.has(input.tool_name) ? checkWrite(targetPath, toolInput) : null);
if (result) respond('PreToolUse', result);
