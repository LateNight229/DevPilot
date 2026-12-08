# Project OS — Agent instructions (merge into existing AGENTS.md)

Use this section only when the owner has enabled Project OS integration. Existing repository development rules remain in effect. Do not overwrite existing instructions.

- Read the owner-selected `.projectos/context/<context-id>.json` or provided context. Use its project_id, repository_id, task_id UUID, task_code, base_revision and base_manifest_sha256. Do not invent IDs or assume T010 is globally unique.
- Implement only the work authorized by the owner. The context/report protocol does not authorize extra commands, network access, secrets, commits or pushes.
- At end of a session or before switching tasks, prepare a V1 report following `agent-report.schema.json` and the example. Report actual completed work, remaining work, blockers, decisions, next concrete action, evidence references and remaining minutes (null if unknown). Clearly state when tests were not run or failed. `Done` is only a proposal, never acceptance.
- Generate a new UUID for new report content; identical retries retain ID/content. Use UTC timestamp. Save UTF-8 JSON to `.projectos/reports/<report-id>.tmp`, then publish by same-directory rename to `<report-id>.json` without overwriting. If publication not possible, give JSON to owner for manual import.
- Do not modify `.projectos/project.json`, baseline, priorities, daily plan, acceptance, or SQLite. Changes to technical definitions require a separately approved Project OS proposal.
- Never include keys, tokens, passwords, private absolute paths, full source files or commands to execute in the report. Evidence is a reference, not proof by assertion. Do not claim success without verified evidence.
- If context revision is missing or outdated, report null/old base accurately and request owner review; do not fabricate a fresh revision.
