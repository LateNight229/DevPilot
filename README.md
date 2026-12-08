# PROJECT OS

Local-first Windows desktop project management for one developer managing many projects. v1.0: portfolio, continuity, personal PM, Git/context/report, AI proposals and optional Core sync. v1.1: separate human-in-the-loop Agent Workspace (Manual/SemiAuto only; future scope).

## Start here
1. Extract this pack into a new or existing repository root. If existing files overlap, compare and merge manually; do not overwrite working changes. No source application is included and no repository is initialized automatically.
2. Open the root in Codex as a PM session. Paste `START_PROMPT.md` (section A). D2 is review-only. Owner reviews exact decisions, then uses section B to approve/freeze and authorize T001 if satisfied.
3. Follow `AGENTS.md` and `PM_AGENT.md` for every task. Use `PROJECT_STATUS.md` and `CHECKPOINT.md` to resume. `docs/dev/TASK_LEDGER.json` is detailed task state, paired with summary. No actual build instructions until T001 produces verified solution.
4. At accepted M1/M2, begin using PROJECT OS itself for actual portfolio and continuity. Use repo ledger as technical task authority until reviewed M4 cutover. See PM_AGENT.md.

## Layout
```
AGENTS.md                    # common mandatory rules
PM_AGENT.md                  # PM procedure
PROJECT_STATUS.md            # derived status summary
CHECKPOINT.md                # latest handoff
CHANGELOG.md                 # decision/change history
README.md
START_PROMPT.md              # D2 then T001 authorization
 docs/shared/                # 3 original direction docs
 docs/v1.0/                  # 10 original design docs: active scope
 docs/v1.1/                  # 12 original design docs: locked future scope
 docs/references/v1.0/       # original schema, backlog/test JSON, integration pack
 docs/references/v1.1/       # AW reference schema, validation, contracts, backlog/test JSON
 docs/review/                # review findings, hashes, validation, signoff template
 docs/dev/                   # detailed ledger and task/report templates
```
`src/`, `tests/` etc. will be created by the appropriate implementation tasks, not this pack. Original design relative paths are preserved as logical references within each version; physical reference files now live in docs/references/<version>. Use README and version directory to resolve basename links; reference ZIPs/validator relative layout retained where applicable. Do not automatically change originals to match paths; if validator needs source layout, run on disposable extracted original pack or set inputs explicitly. No credentials, real project data or baseline dates seeded.

## Current stage
D2 pending; 25 drafts, 78 v1.0 tasks, 70 v1.1 tasks, all not started in seed. No code/runtime tests run. Approved scope does not imply approved design decisions. See PROJECT_STATUS.md.
