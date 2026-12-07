# AI Project Memory Kit v2

A small shared memory layer for coding projects used across multiple AI tools.

## Install in a project

Extract/copy the contents of this ZIP into the PROJECT ROOT — the folder that contains your source project and normally `.git`.

After extraction you should see:

```text
YourProject/
├── AGENTS.md
├── CLAUDE.md
├── .ai/
│   ├── STATE.md
│   ├── TASK.md
│   ├── PROJECT.md
│   ├── DECISIONS.md
│   ├── MAP.md
│   └── README.md
├── .agents/
│   └── rules/
│       └── shared-project-memory.md
└── tools/
    ├── ai-memory-status.sh
    └── ai-memory-status.ps1
```

## Tool routing

- Codex: uses root `AGENTS.md`.
- Cursor: uses root `AGENTS.md`.
- Claude Code: `CLAUDE.md` imports `AGENTS.md`.
- Google Antigravity: workspace adapter under `.agents/rules/` points to `AGENTS.md`.
- Other tools: tell them once to follow root `AGENTS.md`; project knowledge still remains in `.ai/`.

## v2 token-saving safeguards

The shared `AGENTS.md` now includes two strict cross-tool rules:

- **Narrow Error/Bug Resolution:** start from the failing file/stack trace and expand only to direct dependencies or the relevant module. Whole-repository scanning is a last resort.
- **MCP/Automated Testing Efficiency:** run the smallest relevant verification first and keep returned logs/results concise. Broad test runs and large log dumps are reserved for cases where they are actually needed.

These rules are shared through the same root `AGENTS.md`; do not duplicate them in tool-specific memory files.

## First use on an existing project

Open the project in your preferred coding agent and give it your normal task.
The startup rules detect `Memory initialized: NO` and tell the agent to initialize memory using a selective inspection rather than a full recursive scan.

If your tool does not automatically apply repo instructions, use this one-time prompt:

> Read and follow `AGENTS.md` first. Use the shared `.ai/` project memory. Do not scan the whole repository unless the task genuinely requires it.

## Normal future sessions

Just open the same project and work normally. The agent is instructed to read only `STATE.md` + `TASK.md` + recent Git state first, then pull more context only when needed.

## Important

First-time understanding of a completely unknown project cannot cost zero tokens. This kit minimizes the initial inspection and makes future sessions much cheaper by keeping a concise handoff.

Commit these files to Git if you want the memory to travel with the project across machines and tools.

## Optional status helpers

macOS/Linux:

```bash
bash tools/ai-memory-status.sh
```

Windows PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File tools/ai-memory-status.ps1
```

These print the hot memory plus recent Git state; they do not modify the project.
