#!/usr/bin/env node
// Runs a command, saves its full output to .claude/logs/ and prints only what matters:
// one line when it passes, plus warnings; errors, the output tail and the log path when it fails.

import { spawn } from 'node:child_process';
import { mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';

const MAX_ISSUE_LINES = 40;
const TAIL_LINES = 20;
const ISSUE_PATTERN = /\b(error|warning)\b(\s+[A-Za-z]+\d+)?\s*:|^\s*failed\s+\S/i;

const root = path.resolve(process.env.CLAUDE_PROJECT_DIR || process.cwd());
const command = process.argv.slice(2).join(' ');

if (!command) {
  process.stderr.write('Usage: node .claude/tooling/run-quiet.mjs <command> [args...]\n');
  process.exit(2);
}

function createLogName(commandText) {
  const words = commandText.split(/\s+/).slice(0, 2).join('-');
  return `${words.replace(/[^A-Za-z0-9-]/g, '') || 'command'}.log`;
}

function collectIssueLines(lines) {
  return [...new Set(lines.filter((line) => ISSUE_PATTERN.test(line)).map((line) => line.trim()))];
}

function limitIssueLines(issues) {
  const hidden = issues.length - MAX_ISSUE_LINES;
  const shown = issues.slice(0, MAX_ISSUE_LINES);
  return hidden > 0 ? [...shown, `... ${hidden} more in the log`] : shown;
}

function writeLog(output) {
  const logDirectory = path.join(root, '.claude', 'logs');
  mkdirSync(logDirectory, { recursive: true });
  const logPath = path.join(logDirectory, createLogName(command));
  writeFileSync(logPath, output);
  return path.relative(root, logPath);
}

function printReport(exitCode, durationMs, output) {
  const lines = output.split(/\r?\n/).filter((line) => line.trim());
  const issues = collectIssueLines(lines);
  const shownIssues = limitIssueLines(issues);
  const logPath = writeLog(output);
  const seconds = (durationMs / 1000).toFixed(1);
  const report = [];

  if (exitCode === 0) {
    report.push(`OK ${command} (exit 0, ${seconds}s)`, ...shownIssues);
    if (issues.length) report.push(`Log: ${logPath}`);
  } else {
    const tail = lines.slice(-TAIL_LINES).filter((line) => !issues.includes(line.trim()));
    report.push(`FAILED ${command} (exit ${exitCode}, ${seconds}s)`);
    if (issues.length) report.push('Errors and warnings:', ...shownIssues);
    report.push('Output tail:', ...tail, `Log: ${logPath}`);
  }
  process.stdout.write(`${report.join('\n')}\n`);
}

const startedAt = Date.now();
const chunks = [];
const child = spawn(command, { cwd: process.cwd(), shell: true });
child.stdout.on('data', (chunk) => chunks.push(chunk));
child.stderr.on('data', (chunk) => chunks.push(chunk));
child.on('error', (error) => chunks.push(Buffer.from(`${error.message}\n`)));
child.on('close', (code) => {
  const exitCode = code ?? 1;
  printReport(exitCode, Date.now() - startedAt, Buffer.concat(chunks).toString('utf8'));
  process.exit(exitCode);
});
