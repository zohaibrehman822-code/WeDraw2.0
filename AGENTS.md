# Universal AI Project Memory Instructions

This repository uses a shared, tool-independent project memory system.
These instructions are the authoritative entry point for coding agents.

## Core Goal

Resume work with the smallest useful context. Do not re-read the whole repository just to understand what happened previously.

## Session Startup — HOT Context Only

At the beginning of a coding session:

1. Read `.ai/STATE.md`.
2. Read `.ai/TASK.md`.
3. If this is a Git repository, run `git status --short`.
4. If this is a Git repository, run `git log --oneline -8`.
5. Start from the current task/resume point.

Do NOT recursively scan the repository at startup.
Do NOT read large folders, generated files, caches, dependencies, build outputs, or unrelated code simply to "understand the project".

## If Memory Is Not Initialized

If `.ai/STATE.md` says `Memory initialized: NO`:

1. Perform a selective first-time inspection only.
2. Inspect the repository root, primary manifests/config files, and top-level source folders.
3. Detect the likely tech stack and main systems without recursively reading everything.
4. Read only enough representative/central files to create a useful project map.
5. Populate `.ai/PROJECT.md`, `.ai/MAP.md`, `.ai/STATE.md`, and `.ai/TASK.md`.
6. Set `Memory initialized: YES` in `.ai/STATE.md`.
7. Continue the user's task.

A full repository scan is a last resort, not the default initialization method.

## Context Retrieval Order

Use this order whenever more context is needed:

1. `.ai/STATE.md` — current project state and resume point.
2. `.ai/TASK.md` — active task and immediate constraints.
3. Git status / recent commits / targeted diffs.
4. `.ai/MAP.md` — where important code lives.
5. `.ai/PROJECT.md` — stable architecture and project overview.
6. `.ai/DECISIONS.md` — durable decisions and reasons.
7. Relevant source files only.
8. Targeted code search.
9. Broader repository inspection only if the task genuinely requires it.

Do not load all memory files automatically if STATE and TASK are enough.

## While Working

- Inspect only files relevant to the active task and their direct dependencies.
- Prefer targeted search over recursive reading.
- Prefer Git history/diffs for "what changed before" instead of re-reading unrelated code.
- Treat source code, tests, configuration, and current Git state as ground truth when they conflict with stale memory.
- Update stale memory when you discover a conflict.
- Do not duplicate large code snippets inside memory files.
- Do not use memory files as a changelog; Git is the long-term history.

## Error / Bug Resolution — Narrow Scope First

When fixing an error, bug, exception, compile issue, test failure, or unexpected behavior:

1. Never scan the entire repository by default.
2. Start from the error message, stack trace, filename, line number, failing test, or reproducible symptom.
3. Read the directly referenced file first.
4. Follow only direct dependencies required to understand the failure.
5. Search only the relevant module/folder when the exact file is not enough.
6. Do not inspect unrelated scripts, prefabs, scenes, assets, packages, shaders, or configuration files.
7. Expand the search scope gradually and only when evidence requires it.
8. A repository-wide search or broad architecture review is a last resort.
9. Never read generated/cache/build folders for bug orientation unless the failure explicitly originates there. Examples: `Library`, `Temp`, `Logs`, `obj`, `build`, `Build`, `node_modules`, dependency caches, generated artifacts.
10. Stop investigating once there is enough evidence to implement and verify the fix.
11. After a failed verification, return to the failing file/module first; do not re-understand the whole project.
12. If broader inspection becomes necessary, state the concrete reason in the work notes and keep the expansion targeted.

Preferred escalation path:

`error/stack trace -> referenced file -> direct dependency -> relevant folder search -> targeted Git diff/history -> broader search only as last resort`

## MCP / Automated Testing — Token-Efficient Verification

When using MCP servers, Unity automation, browser/game runners, test runners, profilers, linters, build tools, or other external validation tools:

1. Run the smallest relevant test or validation first.
2. Do not run the full test suite, full game flow, full build, or broad profiler capture after every small edit unless required.
3. Keep tool output concise. Return only the useful summary, failures, warnings relevant to the task, failed assertions, and the shortest useful stack trace/log excerpt.
4. Do not dump complete console logs, Editor logs, build logs, network traces, object hierarchies, or profiler data into AI context unless specifically needed.
5. Filter logs by severity, subsystem, test name, exception, or time window whenever the tool supports it.
6. Avoid repeated polling, repeated screenshots, or repeated state snapshots unless the task genuinely requires them.
7. Use screenshots/video only when visual behavior must be verified; prefer one decisive capture over many redundant captures.
8. After a test failure, inspect only the file/module indicated by the failure and its direct dependencies first.
9. Do not re-read the repository after running a test.
10. Re-run the targeted test after the fix. Expand verification only after the targeted check passes.
11. Prefer one broader final verification at a meaningful milestone instead of repeatedly performing broad verification after every edit.
12. If a tool can return structured results, request/consume the smallest structured result that answers pass/fail and exposes the relevant failure details.

Preferred verification path:

`targeted check -> concise failure -> targeted fix -> targeted re-check -> one broader final verification if needed`

## Before Finishing Meaningful Work

Update `.ai/STATE.md` and `.ai/TASK.md` before the session ends or after a meaningful milestone.

### STATE.md should contain only current state

Keep:
- current goal
- completed work that matters to resuming
- current/in-progress work
- important files
- known issues
- verification/test/build status
- next steps
- exact resume point

Remove stale or completed details that no longer help resumption.
Target: under 120 lines.

### TASK.md should contain only the active task

Keep:
- objective
- status
- relevant files
- constraints / do-not-do items
- findings
- next action

Target: under 80 lines.

## Stable Memory Files

Read or update these only when needed:

- `.ai/PROJECT.md` — stable project overview, tech stack, architecture, constraints.
- `.ai/DECISIONS.md` — durable architectural/product decisions with short rationale.
- `.ai/MAP.md` — concise map of important modules/directories/files.

Keep all memory concise. Point to files instead of copying their contents.

## Token-Efficiency Rules

- Never dump entire directories into context without a task-specific reason.
- Never read dependency/vendor/generated folders for orientation.
- Avoid re-reading a file already read in the same session unless it changed or a missing detail requires it.
- Use summaries and file paths in memory, not source-code copies.
- Use recent Git commits as compressed historical context.
- When the current task is narrow, keep context narrow.

## Safety for Existing Projects

Do not modify, delete, reformat, or migrate existing project code merely to initialize memory.
Memory initialization is documentation-only unless the user explicitly asks for code changes.

## Tool Compatibility

`AGENTS.md` is the canonical shared instruction file.
Tool-specific adapter files, when present, must point back to this file rather than duplicate project knowledge.
