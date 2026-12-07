# Shared AI Memory

This folder is the project's tool-independent memory.

Start with the repository's `AGENTS.md`, then read the hot context below.

## Hot memory — normally read every session
- `STATE.md`
- `TASK.md`

## Cold memory — read only when needed
- `PROJECT.md`
- `DECISIONS.md`
- `MAP.md`

## Historical references — targeted reading only
- `MEMORY.md` — older architecture and implementation details; entries may be superseded.
- `TASKS.md` — historical tasks and verification records.

Current source/configuration and concise state/decisions take precedence over historical notes.

## Principle
The project remembers; the AI tool does not need to remember everything itself.
Codex, Cursor, Claude Code, Antigravity, and future tools should all reuse this same memory.

Do not store large source code, full transcripts, or a day-by-day changelog here. Use Git for history.
